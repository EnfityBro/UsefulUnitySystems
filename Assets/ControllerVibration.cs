using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

namespace Enfity.UsefulUnitySystems
{
    /// <summary>
    /// This script allows you to use the VR controller vibration in the game.
    /// </summary>
    /// <remarks>
    /// Requires XR Interaction Toolkit package.
    /// </remarks>
    public static class ControllerVibration
    {
        private static InputDevice leftController;
        private static InputDevice rightController;

        static ControllerVibration()
        {
            InitializeControllers();
        }

        /// <summary>
        /// Enumeration of VR controllers.
        /// </summary>
        [Flags]
        public enum ControllersInfo
        {
            None = 0,
            Left = 1 << 0,
            Right = 1 << 1,
            Both = Left | Right
        }

        /// <summary>
        /// Initializing connected controllers.
        /// </summary>
        /// <remarks>
        /// Call this method only when connecting or reconnecting controllers during the game.
        /// </remarks>
        public static void InitializeControllers()
        {
            // Lists with all connected devices
            List<InputDevice> leftControllers = new List<InputDevice>();
            List<InputDevice> rightControllers = new List<InputDevice>();

            // Put all left/right controllers in the left/right controllers list
            InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Left | InputDeviceCharacteristics.Controller, leftControllers);
            InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Right | InputDeviceCharacteristics.Controller, rightControllers);

            if (leftControllers.Count > 0)
                leftController = leftControllers[0];
            if (rightControllers.Count > 0)
                rightController = rightControllers[0];
        }

        /// <summary>
        /// Sets the vibration to a preset intensity and duration for the selected controllers.
        /// </summary>
        /// <remarks>
        /// The parameters 'intensity' and 'duration' should be in range [0, 1].
        /// </remarks>
        public static void SetControllerVibration(float intensity, float duration, ControllersInfo controllersInfo)
        {
            if (controllersInfo.HasFlag(ControllersInfo.Left) && (leftController != null))
                leftController.SendHapticImpulse(0, Mathf.Clamp01(intensity), Mathf.Clamp01(duration));

            if (controllersInfo.HasFlag(ControllersInfo.Right) && (rightController != null))
                rightController.SendHapticImpulse(0, Mathf.Clamp01(intensity), Mathf.Clamp01(duration));
        }
    }
}



/*

How to use:
1. Just call necessary methods.

*/