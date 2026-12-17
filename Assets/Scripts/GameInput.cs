using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Renegade
{
    internal static class GameInput
    {
        static KeyControl Control(KeyCode code)
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return null;
            if ((int)code >= (int)KeyCode.A && (int)code <= (int)KeyCode.Z)
                return keyboard[(Key)((int)Key.A + (int)code - (int)KeyCode.A)];
            return code switch
            {
                KeyCode.Space => keyboard.spaceKey,
                KeyCode.LeftShift => keyboard.leftShiftKey,
                KeyCode.LeftAlt => keyboard.leftAltKey,
                KeyCode.LeftControl => keyboard.leftCtrlKey,
                KeyCode.Escape => keyboard.escapeKey,
                _ => null
            };
        }

        public static bool GetKey(KeyCode code) => Control(code)?.isPressed == true;
        public static bool GetKeyDown(KeyCode code) => Control(code)?.wasPressedThisFrame == true;
        public static bool GetButtonDown(string name) => name == "Jump" && GetKeyDown(KeyCode.Space);
        public static Vector2 mousePosition => Mouse.current?.position.ReadValue() ?? Vector2.zero;
        static ButtonControl Button(int index) => index == 0 ? Mouse.current?.leftButton : Mouse.current?.rightButton;
        public static bool GetMouseButton(int index) => Button(index)?.isPressed == true;
        public static bool GetMouseButtonDown(int index) => Button(index)?.wasPressedThisFrame == true;
        public static bool GetMouseButtonUp(int index) => Button(index)?.wasReleasedThisFrame == true;
        public static float GetAxis(string name) => name == "Mouse X" ? (Mouse.current?.delta.ReadValue().x ?? 0f) * .1f : 0f;
        public static float GetAxisRaw(string name)
        {
            var k = Keyboard.current;
            if (k == null) return 0f;
            if (name == "Horizontal")
                return (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1 : 0) - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1 : 0);
            return (k.wKey.isPressed || k.upArrowKey.isPressed ? 1 : 0) - (k.sKey.isPressed || k.downArrowKey.isPressed ? 1 : 0);
        }
    }
}
