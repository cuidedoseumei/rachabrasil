using UnityEngine;
#if RB_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
#endif

namespace RachaBrasil.Game
{
    /// <summary>O que o jogador está apertando neste quadro.</summary>
    public struct RaceInputFrame
    {
        /// <summary>Acelerador, 0..1.</summary>
        public float throttle;
        /// <summary>Freio/embreagem segurado (segura para alinhar, solta para largar). Depois da largada o freio é automático.</summary>
        public bool brake;
        /// <summary>Two-step ligado (chave liga/desliga).</summary>
        public bool twoStep;

        // ---- pulsos: verdadeiros só no quadro em que o botão foi apertado
        public bool shiftUp;
        /// <summary>Terminar o burnout e ir alinhar.</summary>
        public bool advance;
        public bool toggleCamera;
        public bool restart;
        /// <summary>Pular a espera depois que o seu carro parou.</summary>
        public bool skip;
        /// <summary>Tirar o pé para salvar o carro (o freio apertado durante a puxada).</summary>
        public bool liftToSave;

        // ---- atalhos da cena de demonstração (os menus de verdade são da Etapa 3)
        public bool nextCar;
        public bool nextPreset;
        public bool nextOpponent;
        public bool nextTrack;
        public bool toggleDistance;
        public bool toggleAutoShift;
        public bool toggleSolo;
    }

    /// <summary>Botões de toque, em fração da tela (x, y a partir do canto inferior esquerdo).</summary>
    public static class RaceTouchLayout
    {
        public static readonly Rect Throttle = new Rect(0.80f, 0.04f, 0.18f, 0.34f);
        public static readonly Rect Shift = new Rect(0.80f, 0.42f, 0.18f, 0.22f);
        public static readonly Rect Brake = new Rect(0.02f, 0.04f, 0.18f, 0.34f);
        /// <summary>"ALINHAR" no burnout; "PULAR" esperando o adversário.</summary>
        public static readonly Rect Action = new Rect(0.02f, 0.42f, 0.18f, 0.18f);
        public static readonly Rect Camera = new Rect(0.89f, 0.86f, 0.09f, 0.11f);
        public static readonly Rect TwoStep = new Rect(0.78f, 0.86f, 0.09f, 0.11f);

        // Painel de resultado.
        public static readonly Rect Restart = new Rect(0.26f, 0.10f, 0.15f, 0.10f);
        public static readonly Rect NextCar = new Rect(0.425f, 0.10f, 0.15f, 0.10f);
        public static readonly Rect NextTrack = new Rect(0.59f, 0.10f, 0.15f, 0.10f);

        /// <summary>Converte para um retângulo de IMGUI (origem em cima) numa tela virtual.</summary>
        public static Rect ToGui(Rect normalized, float width, float height)
        {
            return ToGui(normalized, new Rect(0f, 0f, width, height));
        }

        /// <summary>
        /// Converte para um retângulo de IMGUI dentro de uma área (a área segura da tela, já em
        /// coordenadas de IMGUI), para os botões não caírem embaixo do entalhe do celular.
        /// </summary>
        public static Rect ToGui(Rect normalized, Rect area)
        {
            return new Rect(area.x + normalized.x * area.width, area.y + (1f - normalized.y - normalized.height) * area.height,
                normalized.width * area.width, normalized.height * area.height);
        }

        /// <summary>Área segura da tela em pixels (origem embaixo); a tela inteira se o aparelho não informar.</summary>
        public static Rect SafeArea()
        {
            Rect safe = Screen.safeArea;
            if (safe.width < 1f || safe.height < 1f) safe = new Rect(0f, 0f, Mathf.Max(1, Screen.width), Mathf.Max(1, Screen.height));
            return safe;
        }
    }

    /// <summary>
    /// Controles da corrida: teclado e toque (o mouse conta como um dedo, para testar no editor).
    ///
    ///   Acelerar ........ W ou ↑            | pedal direito (burnout e giro de largada)
    ///   Freio/embreagem . Espaço, S ou ↓    | pedal esquerdo (segure para alinhar, solte para largar)
    ///   Subir marcha .... E, → ou Shift     | botão TROCA
    ///   Alinhar ......... Enter             | botão ALINHAR (fim do burnout)
    ///
    /// Depois da largada o acelerador vai a 100% sozinho; na chegada o carro freia e abre o
    /// paraquedas (se tiver) sozinho. Na puxada o jogador só troca as marchas.
    ///   Two-step ........ T                 | botão 2-STEP
    ///   Câmera .......... C ou Tab          | botão CAM
    ///   De novo ......... R
    ///
    /// Funciona com o Input Manager antigo e com o Input System novo: usa o que estiver ativo em
    /// Project Settings > Player > Active Input Handling.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class RaceInput : MonoBehaviour
    {
        private enum Key
        {
            W, S, Up, Down, Right, Space, E, Shift, P, Q, T, C, Tab, R, Enter, N, B, V, M, K, G, O
        }

        [Tooltip("Mostrar os botões de toque mesmo no computador.")]
        public bool alwaysShowTouchButtons;

        [Tooltip("O mouse conta como um dedo e faz os botões de toque aparecerem (bom para testar no editor). " +
                 "O jogo completo desliga isto: lá o mouse é dos menus, a não ser que a opção de botões de toque esteja ligada.")]
        public bool mouseRevealsTouchButtons = true;

        /// <summary>Os pedais e botões de pilotagem valem (durante a corrida).</summary>
        [HideInInspector] public bool drivingButtonsActive = true;
        /// <summary>Os botões do painel de resultado valem (corrida terminada).</summary>
        [HideInInspector] public bool resultButtonsActive;

        private const int MaxPointers = 8;
        private readonly Vector2[] pointerPositions = new Vector2[MaxPointers];
        private readonly bool[] pointerBegan = new bool[MaxPointers];
        private int pointerCount;
        private bool twoStepOn = true;
        private bool pointerEverUsed;

        private bool MouseCounts
        {
            get { return mouseRevealsTouchButtons || alwaysShowTouchButtons; }
        }

        /// <summary>Comandos do quadro atual. Atualizado antes de todos os outros scripts.</summary>
        public RaceInputFrame Frame { get; private set; }

        public bool TwoStepOn
        {
            get { return twoStepOn; }
            set { twoStepOn = value; }
        }

        /// <summary>O HUD deve desenhar os botões de toque?</summary>
        public bool TouchUiVisible
        {
            get { return alwaysShowTouchButtons || Application.isMobilePlatform || pointerEverUsed; }
        }

        /// <summary>Algum dedo (ou o mouse) está sobre o retângulo?</summary>
        public bool IsHeld(Rect normalized)
        {
            for (int i = 0; i < pointerCount; i++)
                if (Contains(normalized, pointerPositions[i])) return true;
            return false;
        }

        /// <summary>Algum dedo (ou o mouse) começou a tocar o retângulo neste quadro?</summary>
        public bool WasPressed(Rect normalized)
        {
            for (int i = 0; i < pointerCount; i++)
                if (pointerBegan[i] && Contains(normalized, pointerPositions[i])) return true;
            return false;
        }

        private static bool Contains(Rect normalized, Vector2 screenPosition)
        {
            // Os botões são medidos dentro da área segura (igual ao desenho no RaceHud).
            Rect safe = RaceTouchLayout.SafeArea();
            return normalized.Contains(new Vector2((screenPosition.x - safe.x) / safe.width, (screenPosition.y - safe.y) / safe.height));
        }

        private void Update()
        {
            ReadPointers();
            if (pointerCount > 0) pointerEverUsed = true;

            var frame = new RaceInputFrame();

            bool throttle = Held(Key.W) || Held(Key.Up);
            bool brake = Held(Key.Space) || Held(Key.S) || Held(Key.Down);
            frame.shiftUp = Down(Key.E) || Down(Key.Right) || Down(Key.Shift);
            frame.advance = Down(Key.Enter);
            frame.liftToSave = Down(Key.Space) || Down(Key.S) || Down(Key.Down);
            frame.toggleCamera = Down(Key.C) || Down(Key.Tab);
            frame.restart = Down(Key.R);
            frame.skip = Down(Key.Enter);
            frame.nextCar = Down(Key.B);
            frame.nextPreset = Down(Key.G);
            frame.nextOpponent = Down(Key.V);
            frame.nextTrack = Down(Key.N);
            frame.toggleDistance = Down(Key.M);
            frame.toggleAutoShift = Down(Key.K);
            frame.toggleSolo = Down(Key.O);
            if (Down(Key.T)) twoStepOn = !twoStepOn;

            if (WasPressed(RaceTouchLayout.Camera)) frame.toggleCamera = true;

            if (drivingButtonsActive)
            {
                if (IsHeld(RaceTouchLayout.Throttle)) throttle = true;
                if (IsHeld(RaceTouchLayout.Brake)) brake = true;
                if (WasPressed(RaceTouchLayout.Shift)) frame.shiftUp = true;
                if (WasPressed(RaceTouchLayout.Brake)) frame.liftToSave = true;
                if (WasPressed(RaceTouchLayout.Action))
                {
                    frame.advance = true;
                    frame.skip = true;
                }

                if (WasPressed(RaceTouchLayout.TwoStep)) twoStepOn = !twoStepOn;
            }

            if (resultButtonsActive)
            {
                if (WasPressed(RaceTouchLayout.Restart)) frame.restart = true;
                if (WasPressed(RaceTouchLayout.NextCar)) frame.nextCar = true;
                if (WasPressed(RaceTouchLayout.NextTrack)) frame.nextTrack = true;
            }

            frame.throttle = throttle ? 1f : 0f;
            frame.brake = brake;
            frame.twoStep = twoStepOn;
            Frame = frame;
        }

        private void OnDisable()
        {
            // Desligado (nos menus), nenhum comando fica "preso" do último quadro.
            Frame = default(RaceInputFrame);
            pointerCount = 0;
        }

        private void AddPointer(Vector2 position, bool began)
        {
            if (pointerCount >= MaxPointers) return;
            pointerPositions[pointerCount] = position;
            pointerBegan[pointerCount] = began;
            pointerCount++;
        }

        // =====================================================================
        //  LEITURA DOS DISPOSITIVOS
        // =====================================================================

#if RB_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM

        private static UnityEngine.InputSystem.Key Map(Key key)
        {
            switch (key)
            {
                case Key.W: return UnityEngine.InputSystem.Key.W;
                case Key.S: return UnityEngine.InputSystem.Key.S;
                case Key.Up: return UnityEngine.InputSystem.Key.UpArrow;
                case Key.Down: return UnityEngine.InputSystem.Key.DownArrow;
                case Key.Right: return UnityEngine.InputSystem.Key.RightArrow;
                case Key.Space: return UnityEngine.InputSystem.Key.Space;
                case Key.E: return UnityEngine.InputSystem.Key.E;
                case Key.Shift: return UnityEngine.InputSystem.Key.LeftShift;
                case Key.P: return UnityEngine.InputSystem.Key.P;
                case Key.Q: return UnityEngine.InputSystem.Key.Q;
                case Key.T: return UnityEngine.InputSystem.Key.T;
                case Key.C: return UnityEngine.InputSystem.Key.C;
                case Key.Tab: return UnityEngine.InputSystem.Key.Tab;
                case Key.R: return UnityEngine.InputSystem.Key.R;
                case Key.Enter: return UnityEngine.InputSystem.Key.Enter;
                case Key.N: return UnityEngine.InputSystem.Key.N;
                case Key.B: return UnityEngine.InputSystem.Key.B;
                case Key.V: return UnityEngine.InputSystem.Key.V;
                case Key.M: return UnityEngine.InputSystem.Key.M;
                case Key.K: return UnityEngine.InputSystem.Key.K;
                case Key.G: return UnityEngine.InputSystem.Key.G;
                default: return UnityEngine.InputSystem.Key.O;
            }
        }

        private static bool Held(Key key)
        {
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && keyboard[Map(key)].isPressed;
        }

        private static bool Down(Key key)
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return false;
            if (key == Key.Enter && keyboard[UnityEngine.InputSystem.Key.NumpadEnter].wasPressedThisFrame) return true;
            if (key == Key.Shift && keyboard[UnityEngine.InputSystem.Key.RightShift].wasPressedThisFrame) return true;
            return keyboard[Map(key)].wasPressedThisFrame;
        }

        private void ReadPointers()
        {
            pointerCount = 0;
            Touchscreen touchscreen = Touchscreen.current;
            if (touchscreen != null)
            {
                var touches = touchscreen.touches;
                for (int i = 0; i < touches.Count; i++)
                {
                    TouchControl touch = touches[i];
                    if (!touch.press.isPressed) continue;
                    AddPointer(touch.position.ReadValue(), touch.press.wasPressedThisFrame);
                }
            }

            Mouse mouse = Mouse.current;
            if (pointerCount == 0 && MouseCounts && mouse != null && mouse.leftButton.isPressed)
                AddPointer(mouse.position.ReadValue(), mouse.leftButton.wasPressedThisFrame);
        }

#elif ENABLE_LEGACY_INPUT_MANAGER

        private static KeyCode Map(Key key)
        {
            switch (key)
            {
                case Key.W: return KeyCode.W;
                case Key.S: return KeyCode.S;
                case Key.Up: return KeyCode.UpArrow;
                case Key.Down: return KeyCode.DownArrow;
                case Key.Right: return KeyCode.RightArrow;
                case Key.Space: return KeyCode.Space;
                case Key.E: return KeyCode.E;
                case Key.Shift: return KeyCode.LeftShift;
                case Key.P: return KeyCode.P;
                case Key.Q: return KeyCode.Q;
                case Key.T: return KeyCode.T;
                case Key.C: return KeyCode.C;
                case Key.Tab: return KeyCode.Tab;
                case Key.R: return KeyCode.R;
                case Key.Enter: return KeyCode.Return;
                case Key.N: return KeyCode.N;
                case Key.B: return KeyCode.B;
                case Key.V: return KeyCode.V;
                case Key.M: return KeyCode.M;
                case Key.K: return KeyCode.K;
                case Key.G: return KeyCode.G;
                default: return KeyCode.O;
            }
        }

        private static bool Held(Key key)
        {
            return Input.GetKey(Map(key));
        }

        private static bool Down(Key key)
        {
            if (key == Key.Enter && Input.GetKeyDown(KeyCode.KeypadEnter)) return true;
            if (key == Key.Shift && Input.GetKeyDown(KeyCode.RightShift)) return true;
            return Input.GetKeyDown(Map(key));
        }

        private void ReadPointers()
        {
            pointerCount = 0;
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) continue;
                AddPointer(touch.position, touch.phase == TouchPhase.Began);
            }

            // O mouse só conta quando não há dedo na tela (o Unity simula o mouse com o toque).
            if (pointerCount == 0 && MouseCounts && Input.GetMouseButton(0))
                AddPointer(Input.mousePosition, Input.GetMouseButtonDown(0));
        }

#else

        private static bool Held(Key key)
        {
            return false;
        }

        private static bool Down(Key key)
        {
            return false;
        }

        private void ReadPointers()
        {
            pointerCount = 0;
        }

#endif
    }
}
