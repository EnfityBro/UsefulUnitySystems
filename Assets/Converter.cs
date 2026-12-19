using UnityEngine;

namespace Enfity.UsefulUnitySystems
{
    /// <summary>
    /// Class with useful methods for converting different values.
    /// </summary>
    public static class Converter
    {
        /// <summary>
        /// Converts a linear value (0-1) to logarithmic decibels (-80dB to 0dB).
        /// </summary>
        /// <returns>
        /// A float value in logarithmic decibels.
        /// </returns>
        public static float LinearValueToDecibels(float value)
        {
            return (value > 0.01f) ? Mathf.Log10(Mathf.Clamp01(value)) * 20 : -80f;
        }

        /// <summary>
        /// Converts a logarithmic decibels (-80dB to 0dB) to linear value (0-1).
        /// </summary>
        /// <returns>
        /// An linear float value.
        /// </returns>
        public static float DecibelsToLinearValue(float decibels)
        {
            return Mathf.Pow(10f, Mathf.Max(decibels, -80f) / 20f);
        }

        /// <summary>
        /// Converts a Quaternion rotation to Euler angles in degrees,<br/>
        /// normalized to the range [-180, 180].
        /// </summary>
        /// <returns>
        /// A Vector3 rotation normalized to the range [-180, 180].
        /// </returns>
        public static Vector3 QuaternionRotationToDegreesAngle(Quaternion rotation)
        {
            Vector3 euler = rotation.eulerAngles;

            return new Vector3(
                euler.x > 180 ? euler.x - 360 : euler.x,
                euler.y > 180 ? euler.y - 360 : euler.y,
                euler.z > 180 ? euler.z - 360 : euler.z
            );
        }
    }
}



/*

How to use:
1. Just call necessary methods.

*/