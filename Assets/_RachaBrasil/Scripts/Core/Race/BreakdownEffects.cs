using System;
using RachaBrasil.Audio;
using RachaBrasil.Data;

namespace RachaBrasil.Race
{
    /// <summary>O que vaza do carro quebrado e mancha a pista.</summary>
    public enum FluidKind
    {
        None = 0,
        /// <summary>Óleo do motor ou do câmbio: mancha preta e brilhante.</summary>
        Oil = 1,
        /// <summary>Água do radiador com aditivo: verde e rala.</summary>
        Coolant = 2,
        /// <summary>Óleo misturado com água (bloco ou cabeçote trincado): borra marrom-clara.</summary>
        Sludge = 3
    }

    /// <summary>Cor da fumaça: diz o que está queimando ou vazando.</summary>
    public enum SmokeTint
    {
        None = 0,
        /// <summary>Vapor de água: fumaça branca e densa (junta, cabeçote, bloco).</summary>
        White = 1,
        /// <summary>Óleo queimando: azulada (anéis, turbina, válvula).</summary>
        Blue = 2,
        /// <summary>Mistura de tudo: cinza.</summary>
        Grey = 3,
        /// <summary>Combustível e borracha queimando, fogo: preta.</summary>
        Black = 4
    }

    /// <summary>De onde o fluido pinga.</summary>
    public enum LeakSource
    {
        /// <summary>Cárter / bloco, embaixo do motor.</summary>
        Engine = 0,
        /// <summary>Caixa de câmbio, atrás do motor.</summary>
        Gearbox = 1,
        /// <summary>Diferencial / semieixo, no eixo de tração.</summary>
        Differential = 2
    }

    /// <summary>
    /// Como cada tipo de quebra se mostra: o som do momento, o que continua soando depois, o que
    /// vaza no chão, a cor da fumaça, se pode pegar fogo e se voam peças. É o "roteiro" que o som
    /// (<c>GameAudio</c>) e a câmera (<c>CameraManager</c>) seguem.
    /// </summary>
    public struct BreakdownProfile
    {
        public FailureType failure;

        /// <summary>Som do instante da quebra.</summary>
        public Sfx impact;

        /// <summary>Peças soltas batendo enquanto o carro ainda rola (<see cref="SoundLoop.BrokenRattle"/>).</summary>
        public bool rattleWhileRolling;
        /// <summary>Vapor chiando pelo cofre (<see cref="SoundLoop.SteamHiss"/>), 0..1.</summary>
        public float steam01;

        public FluidKind fluid;
        /// <summary>Quanto vaza, 0..1 (1 = o cárter inteiro no chão).</summary>
        public float leak01;
        public LeakSource leakFrom;

        public SmokeTint exhaustSmoke;
        /// <summary>Fumaça pelo escapamento, 0..1.</summary>
        public float exhaustSmoke01;
        public SmokeTint hoodSmoke;
        /// <summary>Fumaça (ou vapor) saindo do cofre do motor, 0..1.</summary>
        public float hoodSmoke01;

        /// <summary>Chance de o óleo cair no coletor quente e pegar fogo no cofre.</summary>
        public float fireChance;
        /// <summary>Bola de fogo pelo escapamento no instante da quebra.</summary>
        public bool exhaustFireball;
        /// <summary>Pedaços de metal que saem do motor/câmbio e ficam na pista.</summary>
        public int debris;
        /// <summary>Faíscas no instante da quebra (metal no asfalto, metal no metal).</summary>
        public int sparks;
        /// <summary>Tranco na carroceria no instante, 0..1.</summary>
        public float jolt01;

        /// <summary>A quebra é no motor (cofre, escapamento): o resto é transmissão.</summary>
        public bool InEngine
        {
            get { return !failure.IsGearbox(); }
        }
    }

    /// <summary>O que de fato aconteceu numa quebra: o perfil e o sorteio do fogo.</summary>
    public struct BreakdownOutcome
    {
        public BreakdownProfile profile;
        /// <summary>Pegou fogo no cofre.</summary>
        public bool fire;
        /// <summary>Segundos entre a quebra e o fogo aparecer (o óleo tem de chegar no coletor).</summary>
        public float fireDelaySec;
    }

    /// <summary>Som de aviso de cada sintoma (antes de quebrar).</summary>
    public struct SymptomSound
    {
        public SoundLoop loop;
        /// <summary>O tom acompanha a rotação do motor (batida, detonação, turbina) ou a velocidade da roda (câmbio).</summary>
        public bool followsWheel;
        /// <summary>Rotação (ou, para o câmbio, m/s de roda) em que o laço foi gravado.</summary>
        public float reference;
        public SmokeTint smoke;
    }

    /// <summary>
    /// Regras da "sonoplastia e visual" das quebras. Tudo aqui é conta pura (sem Unity), para os
    /// testes e para o som e a câmera concordarem: o fogo é sorteado com a mesma semente nos dois.
    /// </summary>
    public static class BreakdownEffects
    {
        /// <summary>Depois de parar, o fogo queima por este tempo e vai apagando (o fiscal chega com o extintor).</summary>
        public const float FireBurnSec = 7f;
        public const float FireFadeSec = 2.5f;
        /// <summary>O vazamento é forte no começo e vai acabando (o cárter esvazia).</summary>
        public const float LeakHalfLifeSec = 3.5f;
        /// <summary>Velocidade acima da qual o vento abafa a fumaça do cofre e espicha o fogo.</summary>
        public const float WindRefMs = 30f;

        public static BreakdownProfile For(FailureType failure)
        {
            var p = new BreakdownProfile { failure = failure, impact = Sfx.EngineBlow, jolt01 = 0.6f };
            switch (failure)
            {
                case FailureType.BielaQuebrada:
                    // Biela para fora do bloco: estouro, ferro batendo, óleo do cárter todo na pista.
                    p.impact = Sfx.RodThrough;
                    p.rattleWhileRolling = true;
                    p.fluid = FluidKind.Oil; p.leak01 = 1f; p.leakFrom = LeakSource.Engine;
                    p.exhaustSmoke = SmokeTint.Blue; p.exhaustSmoke01 = 0.7f;
                    p.hoodSmoke = SmokeTint.Grey; p.hoodSmoke01 = 0.8f;
                    p.fireChance = 0.35f; p.debris = 7; p.sparks = 14; p.jolt01 = 1f;
                    break;
                case FailureType.PistaoFurado:
                    // Pistão furado pela detonação: o óleo sobe pela câmara e sai azul pelo escape.
                    p.impact = Sfx.PistonHoled;
                    p.fluid = FluidKind.Oil; p.leak01 = 0.2f; p.leakFrom = LeakSource.Engine;
                    p.exhaustSmoke = SmokeTint.Blue; p.exhaustSmoke01 = 1f;
                    p.hoodSmoke = SmokeTint.Blue; p.hoodSmoke01 = 0.35f;
                    p.fireChance = 0.05f; p.jolt01 = 0.5f;
                    break;
                case FailureType.JuntaQueimada:
                    // Junta queimada: estalo e a água virando vapor no cilindro e no cofre.
                    p.impact = Sfx.GasketBlown;
                    p.steam01 = 1f;
                    p.fluid = FluidKind.Coolant; p.leak01 = 0.35f; p.leakFrom = LeakSource.Engine;
                    p.exhaustSmoke = SmokeTint.White; p.exhaustSmoke01 = 1f;
                    p.hoodSmoke = SmokeTint.White; p.hoodSmoke01 = 0.7f;
                    p.jolt01 = 0.35f;
                    break;
                case FailureType.ValvulaFlutuou:
                    // Válvula bateu no pistão: clanque, pipoco de escape com fogo e fumaça azul.
                    p.impact = Sfx.ValveDropped;
                    p.rattleWhileRolling = true;
                    p.fluid = FluidKind.Oil; p.leak01 = 0.15f; p.leakFrom = LeakSource.Engine;
                    p.exhaustSmoke = SmokeTint.Blue; p.exhaustSmoke01 = 0.6f;
                    p.exhaustFireball = true; p.fireChance = 0.08f; p.debris = 2; p.jolt01 = 0.6f;
                    break;
                case FailureType.MotorExplodiu:
                    // Nitrometano: o motor explode, a bola de fogo sai por baixo do capô e pelo escape.
                    p.impact = Sfx.NitroExplosion;
                    p.rattleWhileRolling = true;
                    p.fluid = FluidKind.Oil; p.leak01 = 1f; p.leakFrom = LeakSource.Engine;
                    p.exhaustSmoke = SmokeTint.Black; p.exhaustSmoke01 = 1f;
                    p.hoodSmoke = SmokeTint.Black; p.hoodSmoke01 = 1f;
                    p.exhaustFireball = true; p.fireChance = 0.9f; p.debris = 12; p.sparks = 24; p.jolt01 = 1f;
                    break;
                case FailureType.CambioQuebrado:
                    // Câmbio estourado: engrenagem moendo, óleo de câmbio pingando no meio do carro.
                    p.impact = Sfx.GearboxGrenade;
                    p.rattleWhileRolling = true;
                    p.fluid = FluidKind.Oil; p.leak01 = 0.55f; p.leakFrom = LeakSource.Gearbox;
                    p.hoodSmoke = SmokeTint.Grey; p.hoodSmoke01 = 0.15f;
                    p.debris = 4; p.sparks = 10; p.jolt01 = 0.8f;
                    break;
                case FailureType.SemieixoQuebrado:
                    // Semieixo partido: estalo seco, baque e um pouco de óleo do diferencial.
                    p.impact = Sfx.AxleSnap;
                    p.rattleWhileRolling = true;
                    p.fluid = FluidKind.Oil; p.leak01 = 0.3f; p.leakFrom = LeakSource.Differential;
                    p.debris = 2; p.sparks = 12; p.jolt01 = 0.9f;
                    break;
                case FailureType.TurbinaEstourou:
                    // Turbina estourada: grito do rotor, raspado, e o óleo dela virando um fumaceiro azul.
                    p.impact = Sfx.TurboGrenade;
                    p.fluid = FluidKind.Oil; p.leak01 = 0.45f; p.leakFrom = LeakSource.Engine;
                    p.exhaustSmoke = SmokeTint.Blue; p.exhaustSmoke01 = 1f;
                    p.hoodSmoke = SmokeTint.Blue; p.hoodSmoke01 = 0.5f;
                    p.fireChance = 0.25f; p.debris = 3; p.sparks = 6; p.jolt01 = 0.45f;
                    break;
                case FailureType.PistaoQuebrado:
                    // Pistão quebrado: batida forte, blow-by soprando óleo pelo respiro do cofre.
                    p.impact = Sfx.PistonHoled;
                    p.rattleWhileRolling = true;
                    p.fluid = FluidKind.Oil; p.leak01 = 0.4f; p.leakFrom = LeakSource.Engine;
                    p.exhaustSmoke = SmokeTint.Blue; p.exhaustSmoke01 = 0.8f;
                    p.hoodSmoke = SmokeTint.Blue; p.hoodSmoke01 = 0.6f;
                    p.fireChance = 0.1f; p.debris = 1; p.jolt01 = 0.7f;
                    break;
                case FailureType.VirabrequimQuebrado:
                    // Virabrequim partido: baque grave, o motor rangendo até parar e óleo no chão.
                    p.impact = Sfx.CrankSnap;
                    p.rattleWhileRolling = true;
                    p.fluid = FluidKind.Oil; p.leak01 = 0.6f; p.leakFrom = LeakSource.Engine;
                    p.exhaustSmoke = SmokeTint.Grey; p.exhaustSmoke01 = 0.4f;
                    p.hoodSmoke = SmokeTint.Grey; p.hoodSmoke01 = 0.4f;
                    p.fireChance = 0.12f; p.debris = 3; p.sparks = 8; p.jolt01 = 1f;
                    break;
                case FailureType.BlocoRachado:
                    // Bloco rachado: trinco, água e óleo misturados escorrendo, vapor pelo cofre.
                    p.impact = Sfx.BlockCrack;
                    p.steam01 = 0.8f;
                    p.fluid = FluidKind.Sludge; p.leak01 = 0.8f; p.leakFrom = LeakSource.Engine;
                    p.exhaustSmoke = SmokeTint.White; p.exhaustSmoke01 = 0.8f;
                    p.hoodSmoke = SmokeTint.White; p.hoodSmoke01 = 0.8f;
                    p.fireChance = 0.1f; p.jolt01 = 0.6f;
                    break;
                case FailureType.CabecoteTrincado:
                    // Cabeçote trincado: estalo agudo e vapor branco por todo lado.
                    p.impact = Sfx.HeadCrack;
                    p.steam01 = 1f;
                    p.fluid = FluidKind.Coolant; p.leak01 = 0.5f; p.leakFrom = LeakSource.Engine;
                    p.exhaustSmoke = SmokeTint.White; p.exhaustSmoke01 = 1f;
                    p.hoodSmoke = SmokeTint.White; p.hoodSmoke01 = 0.9f;
                    p.jolt01 = 0.4f;
                    break;
                case FailureType.BronzinaFundida:
                    // Bronzina fundida (faltou óleo): o motor trava rangendo, fumaça de óleo queimado no cofre.
                    p.impact = Sfx.CrankSnap;
                    p.rattleWhileRolling = true;
                    p.fluid = FluidKind.Oil; p.leak01 = 0.25f; p.leakFrom = LeakSource.Engine;
                    p.exhaustSmoke = SmokeTint.Blue; p.exhaustSmoke01 = 0.5f;
                    p.hoodSmoke = SmokeTint.Grey; p.hoodSmoke01 = 0.5f;
                    p.fireChance = 0.06f; p.sparks = 4; p.jolt01 = 0.85f;
                    break;
                case FailureType.CardanQuebrado:
                    // Cardã partido: estalo seco, o tubo batendo e raspando no assoalho, faísca por baixo do carro.
                    p.impact = Sfx.AxleSnap;
                    p.rattleWhileRolling = true;
                    p.fluid = FluidKind.Oil; p.leak01 = 0.15f; p.leakFrom = LeakSource.Gearbox;
                    p.debris = 3; p.sparks = 20; p.jolt01 = 0.9f;
                    break;
                default:
                    p.exhaustSmoke = SmokeTint.Grey; p.exhaustSmoke01 = 0.6f;
                    break;
            }

            return p;
        }

        /// <summary>
        /// Semente da quebra: a mesma no som e na câmera (pista e metro em que quebrou), então os
        /// dois "veem" o mesmo fogo.
        /// </summary>
        public static uint SeedFor(int laneIndex, float failureDistanceM)
        {
            uint bits = (uint)BitConverter.ToInt32(BitConverter.GetBytes(failureDistanceM), 0);
            uint seed = bits * 2654435761u ^ (uint)(laneIndex + 1) * 40503u;
            return seed == 0u ? 1u : seed;
        }

        public static BreakdownOutcome Roll(FailureType failure, uint seed)
        {
            BreakdownProfile profile = For(failure);
            float a = Hash01(seed, 1u);
            float b = Hash01(seed, 2u);
            var outcome = new BreakdownOutcome { profile = profile };
            outcome.fire = a < profile.fireChance;
            if (outcome.fire)
                outcome.fireDelaySec = failure == FailureType.MotorExplodiu ? 0f : 0.4f + 1.4f * b;
            return outcome;
        }

        /// <summary>
        /// Tamanho do fogo no cofre, 0..1. Começa quando o óleo chega no coletor, cresce em um
        /// segundo, o vento da corrida espicha, e depois de parado queima um tempo e apaga.
        /// </summary>
        /// <param name="sinceBreakSec">Segundos desde a quebra.</param>
        /// <param name="stoppedSec">Segundos desde que o carro parou (negativo: ainda andando).</param>
        public static float FireLevel(BreakdownOutcome outcome, float sinceBreakSec, float stoppedSec)
        {
            if (!outcome.fire) return 0f;
            float burning = sinceBreakSec - outcome.fireDelaySec;
            if (burning <= 0f) return 0f;
            bool explosion = outcome.profile.failure == FailureType.MotorExplodiu;
            float grow = explosion ? 1f : Clamp01(0.25f + burning / 1.2f);
            if (stoppedSec <= FireBurnSec) return grow;
            return grow * Clamp01(1f - (stoppedSec - FireBurnSec) / FireFadeSec);
        }

        /// <summary>O fogo apagou de vez (o extintor passou): sobra só a fumaça.</summary>
        public static bool FireOut(BreakdownOutcome outcome, float stoppedSec)
        {
            return outcome.fire && stoppedSec > FireBurnSec + FireFadeSec;
        }

        /// <summary>Quanto ainda vaza, 0..1: forte no começo, acabando com o tempo.</summary>
        public static float LeakRate(BreakdownProfile profile, float sinceBreakSec)
        {
            if (profile.fluid == FluidKind.None || profile.leak01 <= 0f) return 0f;
            float t = Math.Max(0f, sinceBreakSec);
            return profile.leak01 * (float)Math.Pow(0.5, t / LeakHalfLifeSec);
        }

        /// <summary>
        /// Raio (m) da poça embaixo do carro parado. Cresce depressa e estabiliza no que vazou;
        /// pouco vazamento faz uma mancha pequena.
        /// </summary>
        public static float PuddleRadiusM(BreakdownProfile profile, float stoppedSec)
        {
            if (profile.fluid == FluidKind.None || profile.leak01 <= 0f || stoppedSec <= 0f) return 0f;
            float full = 0.25f + 0.85f * profile.leak01;
            return full * (1f - (float)Math.Exp(-stoppedSec / 2.2f));
        }

        /// <summary>Fumaça do cofre neste instante, 0..1: o vento abafa andando; parado, sobe toda.</summary>
        public static float HoodSmoke(BreakdownProfile profile, float speedMs, float fire01)
        {
            float wind = Clamp01(speedMs / WindRefMs);
            float smoke = profile.hoodSmoke01 * (1f - 0.55f * wind);
            // Com fogo sempre sai fumaça preta por cima.
            return Math.Max(smoke, fire01 * 0.9f);
        }

        /// <summary>Peças batendo, 0..1: só enquanto o carro rola.</summary>
        public static float RattleVolume(BreakdownProfile profile, float speedMs)
        {
            if (!profile.rattleWhileRolling) return 0f;
            return Clamp01(speedMs / 25f) * (speedMs > 0.3f ? 1f : 0f);
        }

        /// <summary>Vapor chiando, 0..1: forte logo depois e diminuindo, sem sumir de todo.</summary>
        public static float SteamVolume(BreakdownProfile profile, float sinceBreakSec)
        {
            if (profile.steam01 <= 0f) return 0f;
            float t = Math.Max(0f, sinceBreakSec);
            return profile.steam01 * (0.35f + 0.65f * (float)Math.Exp(-t / 4f));
        }

        // =====================================================================
        //  SINTOMAS (antes de quebrar)
        // =====================================================================

        /// <summary>O barulho e a fumaça que avisam de cada quebra.</summary>
        public static SymptomSound Symptom(FailureType cause)
        {
            switch (cause)
            {
                case FailureType.BielaQuebrada:
                case FailureType.VirabrequimQuebrado:
                case FailureType.PistaoQuebrado:
                case FailureType.MotorExplodiu:
                case FailureType.BronzinaFundida:
                    return new SymptomSound
                    {
                        loop = SoundLoop.SymptomKnock, reference = KnockRefRpm,
                        smoke = cause == FailureType.PistaoQuebrado ? SmokeTint.Blue : SmokeTint.Grey
                    };
                case FailureType.PistaoFurado:
                    return new SymptomSound { loop = SoundLoop.SymptomPing, reference = KnockRefRpm, smoke = SmokeTint.Grey };
                case FailureType.ValvulaFlutuou:
                    return new SymptomSound { loop = SoundLoop.LimiterPops, reference = 0f, smoke = SmokeTint.Blue };
                case FailureType.JuntaQueimada:
                case FailureType.CabecoteTrincado:
                case FailureType.BlocoRachado:
                    return new SymptomSound { loop = SoundLoop.SymptomHiss, reference = 0f, smoke = SmokeTint.White };
                case FailureType.TurbinaEstourou:
                    return new SymptomSound { loop = SoundLoop.SymptomTurboScreech, reference = KnockRefRpm, smoke = SmokeTint.Blue };
                case FailureType.CambioQuebrado:
                case FailureType.SemieixoQuebrado:
                case FailureType.CardanQuebrado:
                    return new SymptomSound
                    {
                        loop = SoundLoop.SymptomGearWhine, followsWheel = true, reference = GearWhineRefMs,
                        smoke = SmokeTint.None
                    };
                default:
                    return new SymptomSound { loop = SoundLoop.SymptomKnock, reference = KnockRefRpm, smoke = SmokeTint.Grey };
            }
        }

        /// <summary>Rotação em que o laço da batida (e da detonação) foi gravado.</summary>
        public const float KnockRefRpm = 3000f;
        /// <summary>Velocidade de roda (m/s) em que o uivo do câmbio foi gravado.</summary>
        public const float GearWhineRefMs = 20f;

        /// <summary>Volume do sintoma: aviso baixinho, crítico bem na cara.</summary>
        public static float SymptomVolume(int level)
        {
            return level >= 2 ? 0.85f : (level >= 1 ? 0.35f : 0f);
        }

        /// <summary>Afinação do laço do sintoma pela rotação do motor ou pela velocidade da roda.</summary>
        public static float SymptomPitch(SymptomSound sound, float rpm, float wheelSpeedMs)
        {
            if (sound.reference <= 0f) return 1f;
            float value = sound.followsWheel ? wheelSpeedMs : rpm;
            return Math.Max(0.5f, Math.Min(2.6f, value / sound.reference));
        }

        /// <summary>Fumaça do escape avisando (antes de quebrar), 0..1.</summary>
        public static float SymptomExhaustSmoke(SymptomSound sound, int level)
        {
            if (sound.smoke == SmokeTint.None || level <= 0) return 0f;
            return level >= 2 ? 0.6f : 0.3f;
        }

        // =====================================================================

        private static float Hash01(uint seed, uint salt)
        {
            uint x = seed ^ (salt * 0x9E3779B9u);
            x ^= x >> 16;
            x *= 0x7FEB352Du;
            x ^= x >> 15;
            x *= 0x846CA68Bu;
            x ^= x >> 16;
            return (x & 0xFFFFFFu) / 16777216f;
        }

        private static float Clamp01(float value)
        {
            return value < 0f ? 0f : (value > 1f ? 1f : value);
        }
    }
}
