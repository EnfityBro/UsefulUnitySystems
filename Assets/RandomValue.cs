namespace Enfity.UsefulUnitySystems
{
    /// <summary>
    /// Containes method which tries to minimize duplication of a random int value.
    /// </summary>
    public static class RandomValue
    {
        /// <summary>
        /// Tries to minimize duplication of a random int value from the range [minValue, maxValue).
        /// </summary>
        public static int TryGetUnique(ref int previousRandomValue, int minValue, int maxValue, int attempts = 2)
        {
            if (attempts < 1)
                attempts = 1;

            int currentRandomValue = UnityEngine.Random.Range(minValue, maxValue);

            for (int i = 1; i < attempts; i++)
            {
                if (currentRandomValue != previousRandomValue)
                    break;

                currentRandomValue = UnityEngine.Random.Range(minValue, maxValue);
            }

            previousRandomValue = currentRandomValue;
            return currentRandomValue;
        }
    }
}



/*

How to use:
1. Just call necessary methods.

*/