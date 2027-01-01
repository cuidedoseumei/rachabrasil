using UnityEngine;
#if RB_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
#endif

namespace RachaBrasil.Game
{
    /// <summary>
    /// O "dedo" dos menus: um ponteiro só (primeiro toque ou mouse), a rodinha do mouse e as teclas
    /// Voltar (Esc, que no Android é o botão de voltar) e Confirmar (Enter).
    ///
    /// Os menus não usam os eventos do IMGUI porque eles não chegam ao jogo quando o projeto está no
    /// Input System novo. Este componente lê o dispositivo direto, nos dois sistemas de entrada, e o
    /// <see cref="Ui"/> faz o teste de clique por conta própria.
    /// </summary>
    [DefaultExecutionOrder(-95)]
    public sealed class UiPointer : MonoBehaviour
    {
        /// <summary>Posição na tela, em pixels, a partir do canto inferior esquerdo.</summary>
        public Vector2 Position { get; private set; }

        /// <summary>Existe uma posição válida (há mouse, ou há um dedo na tela).</summary>
        public bool Available { get; private set; }

        public bool Held { get; private set; }
        /// <summary>Apertou neste quadro.</summary>
        public bool Pressed { get; private set; }
        /// <summary>Soltou neste quadro.</summary>
        public bool Released { get; private set; }

        /// <summary>Rodinha do mouse neste quadro: +1 para cima, −1 para baixo.</summary>
        public float Scroll { get; private set; }

        public bool Back { get; private set; }
        public bool Confirm { get; private set; }

        /// <summary>Letras e números digitados no teclado neste quadro ('\b' = apagar). Vazio se nada.</summary>
        public string Typed { get; private set; }

        private void Update()
        {
            bool wasHeld = Held;
            bool held;
            Vector2 position = Position;
            bool available;
            float scroll;
            bool back, confirm;
            Read(ref position, out held, out available, out scroll, out back, out confirm);

            Position = position;
            Available = available || held || wasHeld;
            Held = held;
            Pressed = held && !wasHeld;
            Released = !held && wasHeld;
            Scroll = scroll;
            Back = back;
            Confirm = confirm;
            Typed = ReadTyped();
        }

        private void OnDisable()
        {
            Held = Pressed = Released = Back = Confirm = false;
            Scroll = 0f;
            Typed = "";
        }

#if RB_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM

        private static void Read(ref Vector2 position, out bool held, out bool available, out float scroll,
            out bool back, out bool confirm)
        {
            held = false;
            available = false;
            scroll = 0f;

            Touchscreen touchscreen = Touchscreen.current;
            if (touchscreen != null)
            {
                TouchControl touch = touchscreen.primaryTouch;
                if (touch.press.isPressed)
                {
                    held = true;
                    available = true;
                    position = touch.position.ReadValue();
                }
            }

            Mouse mouse = Mouse.current;
            if (!held && mouse != null)
            {
                available = true;
                position = mouse.position.ReadValue();
                held = mouse.leftButton.isPressed;
                float wheel = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(wheel) > 0.01f) scroll = Mathf.Sign(wheel);
            }

            Keyboard keyboard = Keyboard.current;
            back = keyboard != null && keyboard[UnityEngine.InputSystem.Key.Escape].wasPressedThisFrame;
            confirm = keyboard != null && (keyboard[UnityEngine.InputSystem.Key.Enter].wasPressedThisFrame ||
                                           keyboard[UnityEngine.InputSystem.Key.NumpadEnter].wasPressedThisFrame);
        }

        private static string ReadTyped()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.anyKey.wasPressedThisFrame) return "";
            string typed = "";
            for (var key = UnityEngine.InputSystem.Key.A; key <= UnityEngine.InputSystem.Key.Z; key++)
                if (keyboard[key].wasPressedThisFrame)
                    typed += (char)('A' + (key - UnityEngine.InputSystem.Key.A));
            // No Input System os números vão de 1 a 9 e o 0 vem depois.
            for (int i = 0; i < 10; i++)
                if (keyboard[UnityEngine.InputSystem.Key.Digit1 + i].wasPressedThisFrame)
                    typed += (char)('0' + (i + 1) % 10);
            for (int i = 0; i < 10; i++)
                if (keyboard[UnityEngine.InputSystem.Key.Numpad0 + i].wasPressedThisFrame)
                    typed += (char)('0' + i);
            if (keyboard[UnityEngine.InputSystem.Key.Backspace].wasPressedThisFrame) typed += '\b';
            return typed;
        }

#elif ENABLE_LEGACY_INPUT_MANAGER

        private static string ReadTyped()
        {
            return Input.inputString ?? "";
        }

        private static void Read(ref Vector2 position, out bool held, out bool available, out float scroll,
            out bool back, out bool confirm)
        {
            held = false;
            available = false;
            scroll = 0f;

            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                available = true;
                position = touch.position;
                held = touch.phase != TouchPhase.Ended && touch.phase != TouchPhase.Canceled;
            }
            else if (Input.mousePresent)
            {
                available = true;
                position = Input.mousePosition;
                held = Input.GetMouseButton(0);
                float wheel = Input.mouseScrollDelta.y;
                if (Mathf.Abs(wheel) > 0.01f) scroll = Mathf.Sign(wheel);
            }

            back = Input.GetKeyDown(KeyCode.Escape);
            confirm = Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);
        }

#else

        private static string ReadTyped()
        {
            return "";
        }

        private static void Read(ref Vector2 position, out bool held, out bool available, out float scroll,
            out bool back, out bool confirm)
        {
            held = available = back = confirm = false;
            scroll = 0f;
        }

#endif
    }
}
