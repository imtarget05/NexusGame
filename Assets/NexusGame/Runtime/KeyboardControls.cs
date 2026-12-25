using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace NexusGame.Runtime
{
    internal static class KeyboardControls
    {
        public static Vector3 Movement()
        {
#if ENABLE_INPUT_SYSTEM
            var kb=Keyboard.current;
            if(kb!=null)return new Vector3((kb.dKey.isPressed?1:0)-(kb.aKey.isPressed?1:0),0,(kb.wKey.isPressed?1:0)-(kb.sKey.isPressed?1:0)).normalized;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            return new Vector3((Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0),0,(Input.GetKey(KeyCode.W)?1:0)-(Input.GetKey(KeyCode.S)?1:0)).normalized;
#else
            return Vector3.zero;
#endif
        }
        public static bool ActionPressed()
        {
#if ENABLE_INPUT_SYSTEM
            var kb=Keyboard.current;
            if(kb!=null)return kb.spaceKey.wasPressedThisFrame;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.Space);
#else
            return false;
#endif
        }
        public static bool RestartPressed()
        {
#if ENABLE_INPUT_SYSTEM
            var kb=Keyboard.current;
            if(kb!=null)return kb.rKey.wasPressedThisFrame;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.R);
#else
            return false;
#endif
        }
    }
}
