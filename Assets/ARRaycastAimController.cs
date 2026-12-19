using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace Enfity.UsefulUnitySystems
{
    /// <summary>
    /// This script allows to control the game object attached<br/>
    /// to the scanned plane by the movements of the device.
    /// </summary>
    /// <remarks>
    /// This script designed for AR games only.<br/>
    /// Requires AR Foundation, Google ARCore XR Plugin,<br/>
    /// OpenXR Plugin and XR Interaction Toolkit packages.
    /// </remarks>
    public class ARRaycastAimController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject target;

        [Header("Components")]
        [SerializeField] private Camera arCamera;
        [SerializeField] private ARRaycastManager raycastManager;
        [SerializeField] private ARPlaneManager planeManager;

        private ARPlane currentPlane;
        private List<ARRaycastHit> resultsOfHits;

        private void Awake()
        {
            currentPlane = null;
            resultsOfHits = new List<ARRaycastHit>();
        }

        private void Update()
        {
            if (target != null)
            {
                Vector3 centerOfScreen = arCamera.ViewportToScreenPoint(new Vector3(0.5f, 0.5f, 0));
                raycastManager.Raycast(centerOfScreen, resultsOfHits, TrackableType.PlaneWithinBounds);

                try
                {
                    ARRaycastHit? hit = resultsOfHits[0];
                    currentPlane = planeManager.GetPlane(hit.Value.trackableId);

                    target.transform.position = hit.Value.pose.position;
                    target.transform.rotation = Quaternion.Euler(0, arCamera.transform.rotation.eulerAngles.y, 0);
                }
                catch (System.Exception) { }

                target.SetActive(currentPlane != null);
            }
        }
    }
}



/*

How to use:
1. Attach this script to any game object (or empty game object).
2. In the 'target' field in the Inspector window, assign the target game object (aim).
3. In the 'arCamera' field in the Inspector window, assign the camera which uses AR.
4. In the 'raycastManager' field in the Inspector window, assign the active ARRaycastManager component on the scene
   (it usually located at the 'XR Origin (Mobile AR)' game object).
5. In the 'planeManager' field in the Inspector window, assign the active ARPlaneManager component on the scene
   (it usually located at the 'XR Origin (Mobile AR)' game object).

*/