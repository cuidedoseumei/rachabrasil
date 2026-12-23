using System;
using RachaBrasil.Data;
using RachaBrasil.Garage;
using UnityEngine;

namespace RachaBrasil.Physics
{
    /// <summary>
    /// Simulação longitudinal da puxada. <see cref="Step"/> é o único integrador do jogo: o
    /// <c>DragRaceManager</c> (Etapa 2) o chama em tempo real com os comandos do jogador, e
    /// <see cref="SimulateRun"/> o chama em laço com o piloto automático (IA, previsões, fantasmas).
    /// </summary>
    public static partial class CarPhysicsCalculator
    {
        // =====================================================================
        //  ESTADO INICIAL
        // =====================================================================

        /// <summary>Cria o estado de um carro alinhado, pronto para a largada.</summary>
        public static RunState CreateRunState(VehicleSpec s, RaceDistance distance, RunOptions options)
        {
            var st = new RunState
            {
                targetDistanceM = distance.Meters(),
                rpm = s.idleRpm,
                gear = 1,
                tireTemp01 = options.tireTemp01 >= 0f
                    ? Mathf.Clamp01(options.tireTemp01)
                    : (s.tireOptTempMin + s.tireOptTempMax) * 0.5f,
                burnoutOverheatSec = options.burnoutOverheatSec,
                allowFailures = options.allowFailures,
                torqueFailure = s.torqueFailure,
                boostFailure = s.boostFailure,
                gearboxFailure = s.gearboxFailure,
                overRevFailure = s.overRevFailure
            };

            if (options.allowFailures)
            {
                // A quebra acontece quando o risco acumulado ∫λ dt cruza um limiar sorteado
                // (distribuição exponencial): P(quebrar) = 1 − exp(−∫λ dt).
                var random = new System.Random(options.seed);
                st.engineFailThreshold = SampleFailureThreshold(random);
                st.gearboxFailThreshold = SampleFailureThreshold(random);
            }

            return st;
        }

        private static float SampleFailureThreshold(System.Random random)
        {
            double u = random.NextDouble(); // [0, 1)
            return (float)(-Math.Log(1.0 - u));
        }

        // =====================================================================
        //  PASSO DA SIMULAÇÃO
        // =====================================================================

        /// <summary>
        /// Avança a puxada em <paramref name="dt"/> segundos. Use sempre
        /// <see cref="PhysicsConstants.FixedDt"/> para manter o determinismo.
        ///
        /// Antes da largada: o motor sobe de giro livre (ou segura no two-step) e a turbina enche.
        /// Depois: força do motor → limite de tração → patinação → arrasto → aceleração.
        /// Depois da chegada o mesmo passo cuida da frenagem e do paraquedas.
        /// </summary>
        public static void Step(VehicleSpec s, RunState st, DriverInput input, float dt)
        {
            float throttle = st.broken ? 0f : Mathf.Clamp01(input.throttle);
            st.throttle = throttle;

            if (!st.launched)
            {
                StepStaged(s, st, input, throttle, dt);
                return;
            }

            if (input.parachute && s.hasParachute) st.parachuteDeployed = true;
            if (st.parachuteDeployed) st.parachuteTimer += dt;

            // ------------------------------------------------------------- troca
            if (!st.broken && input.shiftUp && st.shiftTimer <= 0f && st.gear < s.gearCount)
            {
                st.gear++;
                st.shiftTimer = s.shiftTimeSec;
                st.shiftCount++;
            }

            bool shifting = st.shiftTimer > 0f;
            if (shifting) st.shiftTimer -= dt;

            // -------------------------------------------------------------- giro
            // O giro acompanha a RODA de tração (que pode estar girando mais rápido que o chão).
            // Logo depois da largada a embreagem patina: o motor gira solto, acima da roda, e só passa
            // para o câmbio o torque da embreagem (veja ClutchTorqueKgfm). Ela casa quando a roda
            // alcança o giro do motor. Casada, volta a patinar se o motor fizer mais torque do que ela
            // segura (ClutchCapacityKgfm): o giro sobe sem o carro acompanhar.
            float radius = s.tireRadiusM;
            float ratio = s.gearRatios[st.gear - 1] * s.finalDrive;
            float rpmPerMs = 60f * ratio / (2f * Mathf.PI * radius);
            float speed = st.speedMs;
            if (st.wheelSpeedMs < speed) st.wheelSpeedMs = speed;

            float coupledRpm = st.wheelSpeedMs * rpmPerMs;
            // Câmbio automático: o conversor nunca trava; o motor gira solto, puxado pela bomba do conversor.
            bool automatic = s.isAutomatic;
            if (automatic)
            {
                st.clutchLocked = false;
                st.clutchEngaging = false;
            }
            else if (!st.clutchLocked && (st.broken || shifting || coupledRpm >= st.rpm ||
                                          (st.clutchEngaging && !s.clutchSlipper && st.clutchRefTorqueKgfm <= 0f)))
            {
                st.clutchLocked = true;
                st.clutchEngaging = false;
            }
            bool clutchSlipping = !st.clutchLocked;
            float timeTiming = TimeTimingDeg(s, st.time);
            float rpm = clutchSlipping ? st.rpm : coupledRpm;
            st.onLimiter = !st.broken && rpm >= s.revLimitRpm;
            if (rpm > s.revLimitRpm) rpm = s.revLimitRpm;
            if (st.broken) rpm = Mathf.MoveTowards(st.rpm, 0f, 5000f * dt);
            st.rpm = rpm;

            // Controle de tração ativo (injeção completa): lê a patinação do passo anterior.
            UpdateTractionControl(s, st, shifting, dt);

            // ------------------------------------------------------------- turbo
            // Troca comum tira o pé (a pressão cai); engate rápido mantém a turbina cheia. O blow-off deixa a
            // turbina girando na troca (volta a encher logo); sem ele o compressor engasga.
            float boostThrottle = shifting && !s.powerShift ? s.blowOffRetention * throttle : throttle;
            float nitroCv = NitroCvNow(s, st, rpm, throttle, shifting);
            float flowBonus = 1f + PhysicsConstants.NitroSpoolBonus * nitroCv / Mathf.Max(1f, s.naReferencePowerCv);
            st.boostBar = UpdateBoost(s, st.boostBar, rpm, boostThrottle, flowBonus, dt,
                TractionBoostCap(s, st, LaunchBoostCap(s, st)));

            // ------------------------------------------------------------- motor
            // Compensações por tempo da injeção: ponto por tempo e rotação por tempo (corte). O
            // controle de tração atrasa o ponto (menos torque e menos detonação) e depois corta.
            st.ecuTimeTimingDeg = timeTiming - st.tcRetardDeg;
            float lean = 0f;
            float torque = st.broken ? 0f : EngineTorqueKgfm(s, rpm, st.boostBar, throttle, out lean, st.ecuTimeTimingDeg);
            if (nitroCv > 0f && !st.broken) torque = ApplyNitro(s, rpm, st.boostBar, torque, nitroCv, ref lean);
            st.nitroCv = nitroCv;
            if (nitroCv > 0f) st.nitroTime += dt;
            if (st.onLimiter && torque > 0f) torque *= PhysicsConstants.LimiterTorqueFactor;
            if (st.tcCut > 0f && torque > 0f) torque *= 1f - st.tcCut;
            st.ecuTractionCut = false;
            if (s.ecuRpmByTime != null && torque > 0f && !st.onLimiter)
            {
                float cut = TractionCutFactor(s, rpm, st.time);
                if (cut < 1f)
                {
                    torque *= cut;
                    st.ecuTractionCut = true;
                }
            }

            // Torque acima do que a embreagem segura: ela solta e patina.
            if (!automatic && !clutchSlipping && !shifting && !st.broken && torque > ClutchCapacityKgfm(s, st, rpm))
            {
                clutchSlipping = true;
                st.clutchLocked = false;
                st.clutchEngaging = false;
            }

            // Embreagem patinando: o câmbio recebe o torque dela; o que sobra (ou falta) do motor
            // acelera (ou derruba) o giro do motor. Pressão no two-step vira força na saída e o
            // motor fica no giro, com a turbina cheia; pouca força derruba o giro (o carro "morre").
            float clutchTorque;
            float driveTorque;
            if (automatic)
            {
                // Conversor: a bomba puxa (giro/K)² do motor e a turbina devolve isso multiplicado.
                clutchTorque = st.broken ? 0f : ConverterPumpTorqueKgfm(s, rpm, coupledRpm);
                driveTorque = st.broken ? 0f : ConverterTurbineTorqueKgfm(s, rpm, coupledRpm);
                if (shifting) driveTorque *= PhysicsConstants.PowerShiftTorqueFactor;
            }
            else
            {
                clutchTorque = clutchSlipping ? ClutchTorqueKgfm(s, st, rpm) : 0f;
                driveTorque = clutchSlipping ? clutchTorque : torque;
                if (shifting) driveTorque = s.powerShift ? torque * PhysicsConstants.PowerShiftTorqueFactor : 0f;
            }
            st.driveTorqueKgfm = driveTorque;
            if (automatic)
            {
                // Giro do motor implícito (o conversor é duro perto do acoplamento): Δ = dt·A·(T − Tb) / (1 + dt·A·dTb/drpm).
                if (!st.broken)
                {
                    const float probe = 20f;
                    float slope = Mathf.Max(0f, (ConverterPumpTorqueKgfm(s, rpm + probe, coupledRpm) - clutchTorque) / probe);
                    float gain = PhysicsConstants.KgfmToNm * 60f / (2f * Mathf.PI * Mathf.Max(s.engineInertia, 0.01f));
                    float delta = dt * gain * (torque - clutchTorque) / (1f + dt * gain * slope);
                    st.rpm = Mathf.Clamp(rpm + delta, s.idleRpm, s.revLimitRpm);
                }
            }
            else if (clutchSlipping)
            {
                float slipOmega = Mathf.Max(0f, rpm - coupledRpm) * 2f * Mathf.PI / 60f;
                st.clutchSlipEnergyKj += clutchTorque * PhysicsConstants.KgfmToNm * slipOmega * dt / 1000f;
                if (!st.clutchEngaging && !shifting) st.clutchOverloadTime += dt;
                float engineAccel = (torque - clutchTorque) * PhysicsConstants.KgfmToNm / Mathf.Max(s.engineInertia, 0.01f);
                st.rpm = Mathf.Clamp(rpm + engineAccel * dt * 60f / (2f * Mathf.PI), s.idleRpm, s.revLimitRpm);
            }
            float engineForce = driveTorque * PhysicsConstants.KgfmToNm * ratio * s.drivetrainEfficiency / radius;

            // ------------------------------------------------------- resistências
            float weight = s.massKg * PhysicsConstants.Gravity;
            float dragArea = s.dragArea;
            if (st.parachuteDeployed)
                dragArea += PhysicsConstants.ParachuteCdA *
                            Mathf.Clamp01(st.parachuteTimer / PhysicsConstants.ParachuteDeployTimeSec);
            float dragForce = 0.5f * s.airDensity * dragArea * speed * speed;
            float rollingForce = speed > 0.05f ? s.rollingResistance * weight * s.rollingAxleFactor : 0f;
            float brakeForce = speed > 0.05f ? Mathf.Clamp01(input.brake) * s.brakingMu * weight : 0f;
            float resistance = dragForce + rollingForce + brakeForce;

            // ------------------------------------------------------------ tração
            // Dois corpos: o CARRO (massa + rodas livres) e o conjunto GIRANTE (rodas de tração +
            // inércia do motor refletida pela marcha, quando a embreagem está casada).
            float wheelMass = (s.freeWheelInertia > 0f ? s.freeWheelInertia : PhysicsConstants.WheelInertiaKgM2) / (radius * radius);
            float drivenWheelMass = DriveWheelInertia(s) / (radius * radius);
            int drivenWheels = s.drivetrain == DrivetrainType.AWD ? 4 : 2;
            float rotatingMass = drivenWheels * drivenWheelMass +
                                 s.driveshaftInertia * s.finalDrive * s.finalDrive / (radius * radius);
            if (!clutchSlipping && !shifting && !st.broken) rotatingMass += EngineEquivalentMass(s, ratio);
            float carMass = s.massKg + (4 - drivenWheels) * wheelMass;

            float mu = s.muPeak * TireTempGripFactor(s, st.tireTemp01);
            bool liftLimited;
            float tractionLimit = TractionLimitN(s, mu, out liftLimited, st.time);

            // Se o pneu segurar tudo, carro e roda aceleram juntos; isso exige do contato pneu-solo
            // a força "contactForce". Se ela passa do limite de aderência, o pneu se solta.
            float coupledAccel = (engineForce - resistance) / (carMass + rotatingMass);
            float contactForce = carMass * coupledAccel + resistance;
            bool spinning = st.wheelSpeedMs > speed + 0.05f || contactForce > tractionLimit;

            float accel;
            float newWheelSpeed;
            float slipContactForceN = 0f;
            if (spinning)
            {
                // Patinando: atrito cinético < estático, e piora quanto maior o escorregamento.
                float slipRatio = (st.wheelSpeedMs - speed) / (speed + PhysicsConstants.SlipReferenceSpeedMs);
                float tractionForce = tractionLimit * SpinGripFactor(s, slipRatio);
                slipContactForceN = tractionForce;
                accel = (tractionForce - resistance) / carMass;

                // O que sobra de força acelera a roda e o motor: o giro dispara rumo ao corte.
                if (automatic && !st.broken)
                {
                    // Turbina do conversor: a força cai quando a roda alcança o motor (implícito, para não oscilar).
                    const float probeRpm = 20f;
                    float forcePerTorque = PhysicsConstants.KgfmToNm * ratio * s.drivetrainEfficiency / radius;
                    float torqueSlope = (ConverterTurbineTorqueKgfm(s, rpm, coupledRpm + probeRpm) -
                                         ConverterTurbineTorqueKgfm(s, rpm, coupledRpm)) / probeRpm;
                    if (shifting) torqueSlope *= PhysicsConstants.PowerShiftTorqueFactor;
                    float forceSlope = Mathf.Min(0f, torqueSlope * forcePerTorque * rpmPerMs);
                    newWheelSpeed = st.wheelSpeedMs + dt * (engineForce - tractionForce) / (rotatingMass - dt * forceSlope);
                }
                else
                {
                    float wheelAccel = (engineForce - tractionForce) / rotatingMass;
                    newWheelSpeed = st.wheelSpeedMs + wheelAccel * dt;
                }
                if (clutchSlipping)
                {
                    // A embreagem arrasta a roda no máximo até o giro do motor.
                    float clutchSpeed = st.rpm / rpmPerMs;
                    if (newWheelSpeed > clutchSpeed) newWheelSpeed = Mathf.Max(clutchSpeed, st.wheelSpeedMs);
                }

                newWheelSpeed = Mathf.Min(newWheelSpeed, s.revLimitRpm * 1.02f / rpmPerMs);
            }
            else
            {
                accel = contactForce < -tractionLimit ? (-tractionLimit - resistance) / carMass : coupledAccel;
                newWheelSpeed = 0f; // casada: acompanha o carro (ajustado abaixo)
            }

            float newSpeed = Mathf.Max(0f, speed + accel * dt);
            if (newWheelSpeed < newSpeed) newWheelSpeed = newSpeed; // pneu voltou a tracionar
            st.wheelSpeedMs = newWheelSpeed;
            st.slip = (newWheelSpeed - newSpeed) / (newSpeed + PhysicsConstants.SlipReferenceSpeedMs);
            st.wheelSpinning = st.slip > OptimalSlip(s) + PhysicsConstants.SpinCountMargin;
            // O que o pneu esfrega no chão vira calor: força no contato × velocidade de escorregamento.
            float slipPowerKw = slipContactForceN * Mathf.Max(0f, newWheelSpeed - newSpeed) / 1000f;
            st.tireTemp01 = UpdateRunningTireTemp(s, st.tireTemp01, slipPowerKw, dt);

            float newDistance = st.distanceM + (speed + newSpeed) * 0.5f * dt;
            float newTime = st.time + dt;

            // Fração do peso total jogada para trás pela aceleração (squat / empinada visual).
            st.weightTransfer = Mathf.Max(0f, accel / PhysicsConstants.Gravity) * s.cgHeightM / s.wheelbaseM;
            st.frontLifting = s.drivetrain != DrivetrainType.FWD &&
                              st.weightTransfer >= s.frontWeightFraction * PhysicsConstants.FrontLiftTransferFraction;

            RecordCheckpoints(st, newDistance, newTime, newSpeed);

            st.accelMs2 = accel;
            if (!st.finished && accel / PhysicsConstants.Gravity > st.peakAccelG) st.peakAccelG = accel / PhysicsConstants.Gravity;
            st.speedMs = newSpeed;
            st.distanceM = newDistance;
            st.time = newTime;
            if (newSpeed > st.maxSpeedMs) st.maxSpeedMs = newSpeed;

            if (!st.broken && !st.finished)
            {
                float gearboxTorque = automatic ? driveTorque : clutchSlipping ? clutchTorque : torque;
                float tyreTorque = tractionLimit * radius / (ratio * s.drivetrainEfficiency) / PhysicsConstants.KgfmToNm;
                AccumulateStress(s, st, rpm, torque, gearboxTorque, tyreTorque, lean, st.wheelSpinning, throttle, dt);
            }
        }

        /// <summary>Inércia de cada roda de tração (kg·m²); specs antigos sem o valor usam o padrão.</summary>
        private static float DriveWheelInertia(VehicleSpec s)
        {
            return s.driveWheelInertia > 0f ? s.driveWheelInertia : PhysicsConstants.WheelInertiaKgM2;
        }

        /// <summary>Inércia do motor "vista" na roda, em kg equivalentes: I·(relação total)²/r².</summary>
        private static float EngineEquivalentMass(VehicleSpec s, float totalRatio)
        {
            return s.engineInertia * totalRatio * totalRatio / (s.tireRadiusM * s.tireRadiusM);
        }

        /// <summary>
        /// Torque (kgfm, lado do motor) que a embreagem passa enquanto patina.
        /// Na largada, com pedal (original e cerâmica): torque do motor na largada × agarre da peça ×
        /// (giro / giro de largada)² × (1 + aperto × t), até a capacidade. Ela aperta se o motor sobe
        /// e alivia se ele cai, então o motor fica perto do giro de largada; com o tempo o platô fecha
        /// e ela casa. Cerâmica agarra mais e casa rápido.
        /// Deslizante, ou depois que o pedal subiu: a capacidade (veja <see cref="ClutchCapacityKgfm"/>).
        /// </summary>
        public static float ClutchTorqueKgfm(VehicleSpec s, RunState st, float engineRpm)
        {
            float capacity = ClutchCapacityKgfm(s, st, engineRpm);
            if (!st.clutchEngaging || s.clutchSlipper) return capacity;
            float rpmRatio = engineRpm / Mathf.Max(st.launchRpm, 1f);
            float pedal = st.clutchRefTorqueKgfm * Mathf.Pow(Mathf.Max(rpmRatio, 0f), PhysicsConstants.ClutchRpmExponent) *
                          (1f + s.clutchClampPerSec * st.time);
            return Mathf.Min(pedal, capacity);
        }

        /// <summary>
        /// Torque máximo (kgfm) que a embreagem segura no giro dado: nº de discos × atrito × força do platô
        /// × raio, já com o desgaste. Na deslizante, a pressão base das molas mais os contrapesos, que
        /// apertam com o quadrado do giro. Patinando ela esquenta e perde capacidade (o orgânico vitrifica).
        /// </summary>
        public static float ClutchCapacityKgfm(VehicleSpec s, RunState st, float engineRpm)
        {
            float capacity = ClutchCapacityColdKgfm(s, engineRpm);
            if (st == null || s.clutchHeatHalfKj <= 0f) return capacity;
            float heat = st.clutchSlipEnergyKj / s.clutchHeatHalfKj;
            return capacity / (1f + heat * heat);
        }

        /// <summary>Capacidade da embreagem fria no giro dado (kgfm).</summary>
        public static float ClutchCapacityColdKgfm(VehicleSpec s, float engineRpm)
        {
            float capacity = s.clutchCapacityKgfm;
            if (s.clutchSlipper)
            {
                float ratio = Mathf.Max(engineRpm, 0f) / Mathf.Max(s.clutchCounterweightRefRpm, 1f);
                capacity += s.clutchCounterweightKgfm * ratio * ratio;
            }

            return capacity;
        }

        /// <summary>
        /// Fração do atrito máximo com o pneu escorregando (curva de pneu): até o escorregamento do pico
        /// (<see cref="OptimalSlip"/>) ele dá tudo; passando, cai em exponencial até o cinético, 1 − perda por
        /// patinação. A queda é rápida: o pneu que solta de vez dá o atrito cinético, não o de pico.
        /// </summary>
        public static float SpinGripFactor(VehicleSpec s, float slipRatio)
        {
            float over = slipRatio - OptimalSlip(s);
            if (over <= 0f) return 1f;
            return 1f - s.spinLoss * (1f - Mathf.Exp(-over / PhysicsConstants.SlipFalloff));
        }

        /// <summary>Escorregamento do pico de atrito do pneu do carro.</summary>
        public static float OptimalSlip(VehicleSpec s)
        {
            return s.tireOptimalSlip > 0f ? s.tireOptimalSlip : PhysicsConstants.TireOptimalSlip;
        }

        private static void StepStaged(VehicleSpec s, RunState st, DriverInput input, float throttle, float dt)
        {
            st.stagedTime += dt;

            bool twoStep = input.twoStep && s.hasTwoStep && throttle > 0.5f;
            st.twoStepActive = twoStep;

            float targetRpm = twoStep ? s.twoStepRpm : Mathf.Lerp(s.idleRpm, s.revLimitRpm, throttle);
            float freeRev = PhysicsConstants.FreeRevRateRpmPerSec * s.freeRevRateMult * dt;
            if (s.isAutomatic)
            {
                // Trava de largada (transbrake): o carro parado segura a turbina do conversor; o motor sobe só
                // até o giro em que o torque dele iguala o que a bomba pede (o estol), e faz força enchendo o turbo.
                float lean;
                float engine = EngineTorqueKgfm(s, st.rpm, st.boostBar, throttle, out lean, 0f);
                float pump = ConverterPumpTorqueKgfm(s, st.rpm, 0f);
                const float probe = 20f;
                float slope = Mathf.Max(0f, (ConverterPumpTorqueKgfm(s, st.rpm + probe, 0f) - pump) / probe);
                float gain = PhysicsConstants.KgfmToNm * 60f / (2f * Mathf.PI * Mathf.Max(s.engineInertia, 0.01f));
                float loaded = st.rpm + dt * gain * (engine - pump) / (1f + dt * gain * slope);
                float next = Mathf.Min(loaded, Mathf.MoveTowards(st.rpm, targetRpm, freeRev));
                st.rpm = Mathf.Clamp(next, s.idleRpm, s.revLimitRpm);
            }
            else
            {
                st.rpm = Mathf.MoveTowards(st.rpm, targetRpm, freeRev);
            }
            st.onLimiter = !twoStep && st.rpm >= s.revLimitRpm - 1f;
            if (st.onLimiter) st.limiterTime += dt;
            if (st.rpm > st.maxRpm) st.maxRpm = st.rpm;

            if (twoStep) st.twoStepTime += dt;
            // No automático o motor faz força contra o conversor: a turbina enche como em carga.
            float flowBonus = twoStep ? s.twoStepSpoolBonus : s.isAutomatic ? 1f : PhysicsConstants.NoLoadSpoolFactor;
            st.boostBar = UpdateBoost(s, st.boostBar, st.rpm, throttle, flowBonus, dt, LaunchBoostCap(s, st));

            if (input.launch)
            {
                st.launched = true;
                st.launchRpm = st.rpm;
                st.launchedOnTwoStep = twoStep;
                // A embreagem passa o torque que o motor faz no giro e na pressão da largada.
                float launchLean;
                st.clutchRefTorqueKgfm = s.isAutomatic ? 0f : s.clutchGrab *
                                         Mathf.Max(0f, EngineTorqueKgfm(s, st.rpm, st.boostBar, 1f, out launchLean, TimeTimingDeg(s, 0f)));
                st.clutchLocked = false;
                st.clutchEngaging = !s.isAutomatic;
                st.time = 0f;
                st.twoStepActive = false;
            }
        }

        /// <summary>
        /// Registra rollout, 60 pés, 201 m, 402 m e a chegada, interpolando dentro do passo.
        /// Os tempos gravados são ET de pista: contados a partir do rollout.
        /// </summary>
        private static void RecordCheckpoints(RunState st, float newDistance, float newTime, float newSpeed)
        {
            float x0 = st.distanceM;
            if (newDistance <= x0) return;

            if (st.rolloutTime < 0f && newDistance >= PhysicsConstants.RolloutM)
                st.rolloutTime = Interpolate(PhysicsConstants.RolloutM, x0, newDistance, st.time, newTime);
            if (st.rolloutTime < 0f) return;

            if (st.time60ft < 0f && newDistance >= PhysicsConstants.SixtyFeetM)
            {
                st.time60ft = Interpolate(PhysicsConstants.SixtyFeetM, x0, newDistance, st.time, newTime) - st.rolloutTime;
                st.boostAt60ft = st.boostBar;
            }

            if (st.time100 < 0f && newDistance >= PhysicsConstants.Distance100M)
                st.time100 = Interpolate(PhysicsConstants.Distance100M, x0, newDistance, st.time, newTime) - st.rolloutTime;

            if (st.time300 < 0f && newDistance >= PhysicsConstants.Distance300M)
                st.time300 = Interpolate(PhysicsConstants.Distance300M, x0, newDistance, st.time, newTime) - st.rolloutTime;

            if (st.time201 < 0f && newDistance >= PhysicsConstants.Distance201M)
            {
                st.time201 = Interpolate(PhysicsConstants.Distance201M, x0, newDistance, st.time, newTime) - st.rolloutTime;
                st.speed201Ms = Interpolate(PhysicsConstants.Distance201M, x0, newDistance, st.speedMs, newSpeed);
            }

            if (st.time402 < 0f && newDistance >= PhysicsConstants.Distance402M)
            {
                st.time402 = Interpolate(PhysicsConstants.Distance402M, x0, newDistance, st.time, newTime) - st.rolloutTime;
                st.speed402Ms = Interpolate(PhysicsConstants.Distance402M, x0, newDistance, st.speedMs, newSpeed);
            }

            if (!st.finished && newDistance >= st.targetDistanceM)
            {
                st.finished = true;
                st.finishTimeFromLaunch = Interpolate(st.targetDistanceM, x0, newDistance, st.time, newTime);
                st.finishTime = st.finishTimeFromLaunch - st.rolloutTime;
                st.finishSpeedMs = Interpolate(st.targetDistanceM, x0, newDistance, st.speedMs, newSpeed);
            }
        }

        private static float Interpolate(float mark, float x0, float x1, float y0, float y1)
        {
            float f = x1 > x0 ? Mathf.Clamp01((mark - x0) / (x1 - x0)) : 1f;
            return y0 + (y1 - y0) * f;
        }

        // =====================================================================
        //  PILOTO AUTOMÁTICO
        // =====================================================================

        /// <summary>
        /// Comandos do piloto automático para o estado atual. Usado pela IA em tempo real (Etapa 2),
        /// pelo câmbio automático do jogador (só o campo <c>shiftUp</c>) e pelas previsões.
        ///
        /// Regra da corrida: depois da largada o acelerador vai a 100% sozinho, para todo mundo
        /// (jogador, IA e previsões). Ninguém dosa o pé: quem tem potência demais para o pneu
        /// patina, e o remédio é pneu, largura, calibragem, suspensão ou acerto. Cruzou a linha
        /// (ou quebrou), freia e abre o paraquedas se ele estiver instalado.
        /// </summary>
        /// <param name="launchRpm">Giro de saída quando o carro NÃO tem two-step (segura no pé).</param>
        public static DriverInput ComputeAutoInput(VehicleSpec s, RunState st, DriverProfile driver, float launchRpm)
        {
            var input = new DriverInput();

            if (!st.launched)
            {
                if (s.hasTwoStep)
                {
                    input.throttle = 1f;
                    input.twoStep = true;
                }
                else
                {
                    input.throttle = Mathf.InverseLerp(s.idleRpm, s.revLimitRpm, launchRpm);
                }

                input.launch = st.stagedTime >= driver.stagingHoldSec;
                return input;
            }

            if (st.finished || st.broken)
            {
                input.brake = 1f;
                input.parachute = s.hasParachute;
                return input;
            }

            input.throttle = 1f;
            input.shiftUp = ShouldShiftUp(s, st, driver.shiftErrorRpm);
            return input;
        }

        /// <summary>
        /// Hora de subir marcha? Compara o giro "de chão" (sem patinação) com o ponto ideal de troca.
        /// É a lógica do câmbio automático das configurações.
        /// </summary>
        public static bool ShouldShiftUp(VehicleSpec s, RunState st, float shiftErrorRpm = 0f)
        {
            if (!st.launched || st.gear >= s.gearCount || st.shiftTimer > 0f) return false;

            float ratio = s.gearRatios[st.gear - 1] * s.finalDrive;
            float groundRpm = st.speedMs / (2f * Mathf.PI * s.tireRadiusM) * 60f * ratio;
            float shiftAt = Mathf.Min(s.shiftRpm[st.gear - 1] + shiftErrorRpm, s.revLimitRpm - 50f);
            if (s.isAutomatic)
            {
                // Automático: o motor gira acima da roda (o conversor patina um pouco); troca pelo giro do motor
                // quando a turbina já acoplou, ou pela roda quase no ponto.
                return groundRpm >= shiftAt * 0.93f || (st.rpm >= shiftAt && groundRpm >= 0.8f * st.rpm);
            }
            if (groundRpm >= shiftAt) return true;
            // Patinando no corte com o chão quase no giro de troca: sobe marcha para matar a patinação.
            return st.onLimiter && groundRpm >= shiftAt * 0.92f;
        }

        // =====================================================================
        //  PUXADA COMPLETA
        // =====================================================================

        /// <summary>
        /// Simula uma puxada inteira com o piloto automático. Determinística para a mesma semente.
        /// </summary>
        public static RunResult SimulateRun(VehicleSpec s, RaceDistance distance, DriverProfile driver, RunOptions options)
        {
            RunState unused;
            return SimulateRun(s, distance, driver, options, null, out unused);
        }

        private static RunResult SimulateRun(VehicleSpec s, RaceDistance distance, DriverProfile driver, RunOptions options,
            RunLogger logger, out RunState finalState)
        {
            if (driver == null) driver = DriverProfile.Ideal();

            // Giro de largada: fixo do perfil, ou o do two-step do acerto, ou o melhor "no pé".
            float launchRpm = driver.launchRpm;
            if (launchRpm <= 0f)
                launchRpm = s.hasTwoStep && !driver.optimizeLaunch
                    ? s.twoStepRpm
                    : FindBestLaunchRpm(s, driver, options.tireTemp01);

            float tunedTwoStep = s.twoStepRpm;
            if (s.hasTwoStep)
                s.twoStepRpm = Mathf.Clamp(launchRpm, s.idleRpm + 600f, s.revLimitRpm - 200f);

            RunState st = CreateRunState(s, distance, options);
            RunAuto(s, st, driver, launchRpm, st.targetDistanceM, logger);
            s.twoStepRpm = tunedTwoStep;
            finalState = st;

            return CreateRunResult(st, distance, driver.reactionTimeSec);
        }

        /// <summary>
        /// Monta o <see cref="RunResult"/> a partir do estado final de uma puxada — simulada ou
        /// pilotada em tempo real pelo <c>DragRaceSession</c>.
        /// </summary>
        public static RunResult CreateRunResult(RunState st, RaceDistance distance, float reactionTimeSec)
        {
            var result = new RunResult
            {
                distance = distance,
                finished = st.finished && !st.broken,
                failure = st.failure,
                failureDistanceM = st.failureDistanceM,
                reactionTimeSec = reactionTimeSec,
                launchRpm = st.launchRpm,
                time60ft = st.time60ft,
                time100 = st.time100,
                time201 = st.time201,
                speed201Kmh = st.speed201Ms * PhysicsConstants.MsToKmh,
                time300 = st.time300,
                state = st
            };

            if (result.finished)
            {
                result.elapsedTime = st.finishTime;
                result.timeFromLaunch = st.finishTimeFromLaunch;
                result.trapSpeedKmh = st.finishSpeedMs * PhysicsConstants.MsToKmh;
            }

            return result;
        }

        /// <summary>
        /// Procura o giro de largada que dá o menor tempo nos primeiros 60 m (largada + recuperação):
        /// baixo demais o motor "morre" (e a turbina não enche); alto demais só patina.
        /// </summary>
        /// <param name="stepRpm">De quanto em quanto giro a procura testa (250 rpm no acerto completo).</param>
        public static float FindBestLaunchRpm(VehicleSpec s, DriverProfile driver, float tireTemp01 = -1f, float stepRpm = 250f)
        {
            if (driver == null) driver = DriverProfile.Ideal();

            const float probeDistance = 60f;
            float tunedTwoStep = s.twoStepRpm;
            float min = Mathf.Max(s.idleRpm + 600f, 1500f);
            float max = s.revLimitRpm - 200f;
            float bestRpm = Mathf.Min(s.peakTorqueRpm, max);
            float bestTime = float.MaxValue;
            RunOptions options = RunOptions.Prediction();
            options.tireTemp01 = tireTemp01;

            for (float rpm = min; rpm <= max; rpm += stepRpm)
            {
                if (s.hasTwoStep) s.twoStepRpm = rpm;
                RunState st = CreateRunState(s, RaceDistance.M201, options);
                RunAuto(s, st, driver, rpm, probeDistance);
                if (st.distanceM < probeDistance) continue;
                // Com margem de segurança: tranco no câmbio e calor da embreagem entram como tempo.
                float score = TuneSafety.Score(st.time, TuneSafety.LaunchExcess(s, st));
                if (score < bestTime)
                {
                    bestTime = score;
                    bestRpm = rpm;
                }
            }

            s.twoStepRpm = tunedTwoStep;
            return bestRpm;
        }

        /// <summary>
        /// Acerto da largada de quem tem injeção programável: procura a pressão de largada (e, para
        /// cada uma, o melhor giro do two-step) que dá a puxada mais rápida, da pressão cheia até quase a
        /// turbina vazia. Carro forte em pneu fraco sai melhor com pouca pressão e deixa a rampa encher a
        /// turbina; carro que não patina fica com a pressão cheia.
        /// Sem pressão de largada configurável, devolve a do carro e só acha o giro.
        /// </summary>
        public static float FindBestLaunchBoost(VehicleSpec s, DriverProfile driver, RaceDistance distance, float tireTemp01,
            out float bestRpm)
        {
            float rampSec;
            return FindBestLaunchBoost(s, driver, distance, tireTemp01, out bestRpm, out rampSec);
        }

        /// <summary>Rampas testadas pelo acerto de largada, além da padrão (a última segura a 1ª inteira).</summary>
        private static readonly float[] LaunchRampCandidatesSec =
        {
            TuningRules.LaunchBoostRampMinSec, 1f, 2.5f, 4f, TuningRules.LaunchBoostRampHoldSec
        };

        /// <summary>
        /// Igual, e também escolhe a rampa da pressão de largada: rápida em pista boa, lenta (ou
        /// segurando a 1ª inteira) em pista lisa, onde encher a turbina cedo só faz patinar.
        /// </summary>
        /// <param name="quick">
        /// Procura grossa, umas quatro vezes mais barata (para o carro do adversário, que depois é levado ao tempo
        /// da etapa): metade dos degraus de pressão e de giro, as outras rampas só em volta da melhor pressão e o
        /// refino do giro só em volta do achado. Pode ficar alguns centésimos atrás da procura completa.
        /// </param>
        public static float FindBestLaunchBoost(VehicleSpec s, DriverProfile driver, RaceDistance distance, float tireTemp01,
            out float bestRpm, out float bestRampSec, bool quick = false)
        {
            if (driver == null) driver = DriverProfile.Ideal();
            bestRampSec = s.launchBoostRampSec;
            float rpmStep = quick ? 500f : 250f;
            if (!s.hasTurbo || !s.hasLaunchBoost || !s.hasTwoStep)
            {
                bestRpm = FindBestLaunchRpm(s, driver, tireTemp01, rpmStep);
                return s.launchBoostBar;
            }

            float tunedRpm = s.twoStepRpm;
            float tunedBoost = s.launchBoostBar;
            float tunedRamp = s.launchBoostRampSec;

            float top = s.targetBoostBar;
            float low = TuningRules.LaunchBoostMinBar;
            // Passo de 0,1 bar (mais largo em pressão muito alta), até quase a turbina vazia.
            float step = quick
                ? Mathf.Max(0.2f, Mathf.Round((top - low) / 8f / 0.05f) * 0.05f)
                : Mathf.Max(0.1f, Mathf.Round((top - low) / 20f / 0.05f) * 0.05f);
            int count = Mathf.CeilToInt((top - low) / step - 0.001f);
            var boosts = new float[count + 1];
            var rpms = new float[count + 1];
            float bestBoost = top;
            float bestTime = float.MaxValue;
            int bestIndex = 0;
            bestRpm = tunedRpm;
            bestRampSec = TuningRules.LaunchBoostRampDefaultSec;

            // 1) Rampa padrão, da pressão cheia para baixo: só baixa se ganhar tempo de verdade.
            s.launchBoostRampSec = TuningRules.LaunchBoostRampDefaultSec;
            for (int i = 0; i <= count; i++)
            {
                // i = 0: pressão cheia; i = count: a mínima.
                float boost = i == 0 ? top : i == count ? low : Mathf.Round((top - i * step) / 0.05f) * 0.05f;
                boosts[i] = s.launchBoostBar = Mathf.Clamp(boost, low, top);
                rpms[i] = FindBestLaunchRpm(s, driver, tireTemp01, rpmStep);
                float time = SafeLaunchRunTime(s, driver, distance, tireTemp01, rpms[i]);
                if (time < bestTime - 0.002f)
                {
                    bestTime = time;
                    bestBoost = boosts[i];
                    bestRpm = rpms[i];
                    bestIndex = i;
                }
            }

            // Na procura grossa as outras rampas só entram na melhor pressão e nas duas vizinhas.
            int rampFrom = quick ? Mathf.Max(1, bestIndex - 1) : 1;
            int rampTo = quick ? Mathf.Min(count, bestIndex + 1) : count;

            // 2) As outras rampas, com o giro já achado para cada pressão (com pressão cheia a rampa
            //    não faz nada, então começa da segunda).
            for (int r = 0; r < LaunchRampCandidatesSec.Length; r++)
            {
                s.launchBoostRampSec = LaunchRampCandidatesSec[r];
                for (int i = rampFrom; i <= rampTo; i++)
                {
                    s.launchBoostBar = boosts[i];
                    float time = SafeLaunchRunTime(s, driver, distance, tireTemp01, rpms[i]);
                    if (time < bestTime - 0.002f)
                    {
                        bestTime = time;
                        bestBoost = boosts[i];
                        bestRpm = rpms[i];
                        bestRampSec = LaunchRampCandidatesSec[r];
                    }
                }
            }

            // 3) Refina o giro com a puxada inteira: a rampa vai além dos 60 m da busca rápida.
            s.launchBoostBar = bestBoost;
            s.launchBoostRampSec = bestRampSec;
            float minRpm = Mathf.Max(s.idleRpm + 600f, 1500f);
            float maxRpm = s.revLimitRpm - 200f;
            if (quick)
            {
                // Só em volta do giro achado (a procura grossa andou de 500 em 500).
                float around = bestRpm;
                minRpm = Mathf.Max(minRpm, around - 250f);
                maxRpm = Mathf.Min(maxRpm, around + 250f);
            }

            for (float rpm = minRpm; rpm <= maxRpm; rpm += 250f)
            {
                float time = SafeLaunchRunTime(s, driver, distance, tireTemp01, rpm);
                if (time < bestTime - 0.001f)
                {
                    bestTime = time;
                    bestRpm = rpm;
                }
            }

            s.twoStepRpm = tunedRpm;
            s.launchBoostBar = tunedBoost;
            s.launchBoostRampSec = tunedRamp;
            return bestBoost;
        }

        /// <summary>
        /// Tempo da puxada (da largada à chegada) com o piloto automático e este giro de largada:
        /// o do two-step, se o carro tiver, ou o "no pé". <see cref="float.MaxValue"/> se não completar.
        /// </summary>
        public static float LaunchRunTime(VehicleSpec s, DriverProfile driver, RaceDistance distance, float tireTemp01,
            float launchRpm)
        {
            if (driver == null) driver = DriverProfile.Ideal();
            float tunedTwoStep = s.twoStepRpm;
            if (s.hasTwoStep) s.twoStepRpm = Mathf.Clamp(launchRpm, s.idleRpm + 600f, s.revLimitRpm - 200f);
            RunOptions options = RunOptions.Prediction();
            options.tireTemp01 = tireTemp01;
            RunState st = CreateRunState(s, distance, options);
            RunAuto(s, st, driver, launchRpm, st.targetDistanceM);
            s.twoStepRpm = tunedTwoStep;
            return st.finished && !st.broken ? st.finishTimeFromLaunch : float.MaxValue;
        }

        /// <summary>
        /// O mesmo tempo com a multa da margem de segurança (<see cref="TuneSafety"/>): o que todo acerto
        /// automático minimiza. Dentro da margem é o tempo puro.
        /// </summary>
        /// <param name="includeEngine">O risco do motor também entra na margem (para acertos que mudam o torque, como o ponto).</param>
        public static float SafeLaunchRunTime(VehicleSpec s, DriverProfile driver, RaceDistance distance, float tireTemp01,
            float launchRpm, bool includeEngine = false)
        {
            if (driver == null) driver = DriverProfile.Ideal();
            float tunedTwoStep = s.twoStepRpm;
            if (s.hasTwoStep) s.twoStepRpm = Mathf.Clamp(launchRpm, s.idleRpm + 600f, s.revLimitRpm - 200f);
            RunOptions options = RunOptions.Prediction();
            options.tireTemp01 = tireTemp01;
            RunState st = CreateRunState(s, distance, options);
            RunAuto(s, st, driver, launchRpm, st.targetDistanceM);
            s.twoStepRpm = tunedTwoStep;
            if (!st.finished || st.broken) return float.MaxValue;
            float excess = includeEngine ? TuneSafety.FullExcess(s, st) : TuneSafety.LaunchExcess(s, st);
            return TuneSafety.Score(st.finishTimeFromLaunch, excess);
        }

        /// <summary>
        /// Largar sem two-step (turbina vazia, giro no pé) é mais rápido que com ele neste giro?
        /// Acontece em carro de tração dianteira que patina com qualquer pressão: a turbina vazia é a
        /// única largada que agarra. <paramref name="gainSec"/> é quanto se ganha desligando.
        /// </summary>
        public static bool LaunchesBetterWithoutTwoStep(VehicleSpec s, DriverProfile driver, RaceDistance distance,
            float tireTemp01, float twoStepRpm, float minGainSec, out float noTwoStepRpm, out float gainSec)
        {
            noTwoStepRpm = 0f;
            gainSec = 0f;
            if (!s.hasTwoStep) return false;

            float withTwoStep = SafeLaunchRunTime(s, driver, distance, tireTemp01, twoStepRpm);
            s.hasTwoStep = false;
            noTwoStepRpm = FindBestLaunchRpm(s, driver, tireTemp01);
            float without = SafeLaunchRunTime(s, driver, distance, tireTemp01, noTwoStepRpm);
            s.hasTwoStep = true;

            if (without >= float.MaxValue) return false;
            gainSec = withTwoStep >= float.MaxValue ? 1f : withTwoStep - without;
            return gainSec >= minGainSec;
        }

        private static void RunAuto(VehicleSpec s, RunState st, DriverProfile driver, float launchRpm, float stopDistanceM,
            RunLogger logger = null)
        {
            float dt = PhysicsConstants.FixedDt;
            int maxSteps = Mathf.CeilToInt((PhysicsConstants.MaxRunTimeSec + driver.stagingHoldSec) / dt);
            for (int i = 0; i < maxSteps; i++)
            {
                DriverInput input = ComputeAutoInput(s, st, driver, launchRpm);
                Step(s, st, input, dt);
                if (logger != null) logger.Record(st, dt);
                if (st.broken || st.distanceM >= stopDistanceM) break;
            }
        }
    }
}
