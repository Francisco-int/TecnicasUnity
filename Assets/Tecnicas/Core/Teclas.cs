using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Tecnicas
{
    /// <summary>
    /// Lee teclas funcione el proyecto con el Input System nuevo o con el Input Manager viejo.
    /// (Unity 6 a veces viene solo con el nuevo y Input.GetKeyDown tira error.)
    /// </summary>
    public static class Teclas
    {
        public static bool Bajada(KeyCode tecla)
        {
#if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current;
            if (kb == null) return false;
            switch (tecla)
            {
                case KeyCode.Space: return kb.spaceKey.wasPressedThisFrame;
                case KeyCode.Escape: return kb.escapeKey.wasPressedThisFrame;
                case KeyCode.F9: return kb.f9Key.wasPressedThisFrame;
                case KeyCode.F10: return kb.f10Key.wasPressedThisFrame;
                case KeyCode.Return: return kb.enterKey.wasPressedThisFrame;
                default:
                    // Letras A-Z y números 0-9
                    if (tecla >= KeyCode.A && tecla <= KeyCode.Z)
                        return kb[Key.A + (tecla - KeyCode.A)].wasPressedThisFrame;
                    if (tecla >= KeyCode.Alpha0 && tecla <= KeyCode.Alpha9)
                    {
                        int n = tecla - KeyCode.Alpha0; // en el Input System el 0 va después del 9
                        return kb[n == 0 ? Key.Digit0 : Key.Digit1 + (n - 1)].wasPressedThisFrame;
                    }
                    return false;
            }
#else
            return Input.GetKeyDown(tecla);
#endif
        }
    }
}
