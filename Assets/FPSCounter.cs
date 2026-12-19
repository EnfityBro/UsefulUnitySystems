using UnityEngine;

namespace Enfity.UsefulUnitySystems
{
    /// <summary>
    /// FPS counter class.
    /// </summary>
    public class FPSCounter : MonoBehaviour
    {
        /// <summary>
        /// Current frames per second count.
        /// </summary>
        public int FPS { get; private set; }

        private int frameCounter = 0;
        private float timeCounter = 0.0f;

        private void Update()
        {
            frameCounter++;
            timeCounter += Time.deltaTime;

            if (timeCounter >= 1.0f)
            {
                timeCounter = 0.0f;
                FPS = frameCounter;
                frameCounter = 0;
            }
        }
    }
}



/*

How to use:
1. Attach this script on an empty game object.
2. Receive a reference to this script.
3. Get the current FPS count by the FPS property.

*/