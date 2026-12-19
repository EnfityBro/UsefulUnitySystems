using System;
using System.Collections.Generic;

namespace Enfity.UsefulUnitySystems
{
    /// <summary>
    /// This class provides extension methods for lists.
    /// </summary>
    public static class ListExtensions
    {
        /// <summary>
        /// Shuffles the list using the Fisher-Yates algorithm.
        /// </summary>
        public static void Shuffle<T>(this IList<T> list)
        {
            if (list == null)
                throw new ArgumentNullException(nameof(list));

            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);

                T temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
        }

        /// <summary>
        /// Returns true if the array is null or has zero length, otherwise returns false.
        /// </summary>
        public static bool IsNullOrEmpty<T>(this IList<T> list)
        {
            return (list == null) || (list.Count == 0);
        }
    }
}



/*

How to use:
1. Just call necessary methods as extensions.

*/