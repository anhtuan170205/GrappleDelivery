using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace GrappleDelivery.Runtime
{
    internal static class GameplayInput
    {
        public static float ReadMove()
        {
            var move = 0f;

#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null)
            {
                if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                {
                    move -= 1f;
                }

                if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                {
                    move += 1f;
                }

                return move;
            }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            {
                move -= 1f;
            }

            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            {
                move += 1f;
            }
#endif

            return move;
        }

        public static bool WasPressed(GameplayInputAction action)
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null || Mouse.current != null)
            {
                switch (action)
                {
                    case GameplayInputAction.Jump:
                        return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
                    case GameplayInputAction.Grapple:
                        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
                    case GameplayInputAction.Interact:
                        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
                    case GameplayInputAction.Throw:
                        return (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame) ||
                               (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame);
                    case GameplayInputAction.Restart:
                        return Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;
                }
            }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
            switch (action)
            {
                case GameplayInputAction.Jump:
                    return Input.GetKeyDown(KeyCode.Space);
                case GameplayInputAction.Grapple:
                    return Input.GetMouseButtonDown(0);
                case GameplayInputAction.Interact:
                    return Input.GetKeyDown(KeyCode.E);
                case GameplayInputAction.Throw:
                    return Input.GetKeyDown(KeyCode.Q) || Input.GetMouseButtonDown(1);
                case GameplayInputAction.Restart:
                    return Input.GetKeyDown(KeyCode.R);
            }
#endif

            return false;
        }

        public static bool WasReleased(GameplayInputAction action)
        {
#if ENABLE_INPUT_SYSTEM
            if (action == GameplayInputAction.Grapple && Mouse.current != null)
            {
                return Mouse.current.leftButton.wasReleasedThisFrame;
            }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
            if (action == GameplayInputAction.Grapple)
            {
                return Input.GetMouseButtonUp(0);
            }
#endif

            return false;
        }

        public static Vector2 MouseWorldPosition()
        {
            var camera = Camera.main;
            if (camera == null)
            {
                return Vector2.zero;
            }

            var screenPosition = Vector2.zero;

#if ENABLE_INPUT_SYSTEM
            if (Mouse.current != null)
            {
                screenPosition = Mouse.current.position.ReadValue();
                return camera.ScreenToWorldPoint(screenPosition);
            }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
            screenPosition = Input.mousePosition;
#endif

            return camera.ScreenToWorldPoint(screenPosition);
        }
    }
}
