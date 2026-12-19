using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;

namespace Enfity.UsefulUnitySystems
{
    /// <summary>
    /// This script automatically creates a XR Device Simulator object<br/>
    /// on the game scene only in Unity editor mode.
    /// </summary>
    /// <remarks>
    /// Requires XR Interaction Toolkit package with installed XR Device Simulator.
    /// </remarks>
    public class AutoDeviceSimulator : MonoBehaviour
    {
        #if UNITY_EDITOR
        [SerializeField] private XRDeviceSimulator deviceSimulator;
        private static bool isInitialized;

        private void Awake()
        {
            if (!isInitialized)
            {
                isInitialized = true;
                DontDestroyOnLoad(Instantiate(deviceSimulator.gameObject));
            }
        }
        #endif
    }
}



/*

How to use:
1. Attach this script to any game object.
2. In the 'deviceSimulator' field in the Inspector window, assign the 'XR Device Simulator' prefab from 'Samples/XR Interaction Toolkit/YOUR_VERSION/XR Device Simulator/' folder.

*/