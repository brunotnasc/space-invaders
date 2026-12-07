using System;
using System.Reflection;
using UnityEngine;

namespace SpaceInvaders.Tests.EditMode
{
    internal static class EditModeTestUtility
    {
        private const BindingFlags AwakeFlags =
            BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly;

        /// <summary>
        /// Unity EditMode tests do not automatically run Awake() on MonoBehaviours without [ExecuteAlways].
        /// Invokes the most-derived Awake() method once so components initialize identically to Play Mode.
        /// </summary>
        public static void InvokeAwake(MonoBehaviour component)
        {
            Type type = component.GetType();
            while (type != null && type != typeof(MonoBehaviour))
            {
                MethodInfo awake = type.GetMethod("Awake", AwakeFlags);
                if (awake != null)
                {
                    awake.Invoke(component, null);
                    return;
                }
                type = type.BaseType;
            }
        }
    }
}
