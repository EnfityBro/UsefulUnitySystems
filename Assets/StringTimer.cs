namespace Enfity.UsefulUnitySystems
{
    /// <summary>
    /// Converter from integer format to string time format.
    /// </summary>
    public static class StringTimer
    {
        /// <summary>
        /// Converts seconds to a string like 'mm:ss' and 'hh:mm:ss' if the seconds count is more than 3600.
        /// </summary>
        public static string ElectronicFormat(int time)
        {
            if (time < 0)
                time = 0;

            int hours = time / 3600;
            int minutes = (time % 3600) / 60;
            int seconds = time % 60;

            return hours > 0
                ? $"{hours:00}:{minutes:00}:{seconds:00}"
                : $"{minutes:00}:{seconds:00}";
        }

        /// <summary>
        /// Converts seconds to a string like 'mm:ss' and 'hh:mm:ss' if the seconds count is more than 3600.
        /// </summary>
        public static string ElectronicFormat(float time)
        {
            return ElectronicFormat((int)time);
        }

        /// <summary>
        /// Converts seconds to a string like '_s', '_m _s' if the seconds count is more than 60 and '_h _m _s' if the seconds count is more than 3600.
        /// </summary>
        public static string TextFormat(int time)
        {
            if (time < 0)
                time = 0;

            int hours = time / 3600;
            int minutes = (time % 3600) / 60;
            int seconds = time % 60;

            if (hours > 0)
            {
                return minutes > 0 && seconds > 0 ? $"{hours}h {minutes}m {seconds}s"
                     : minutes > 0 ? $"{hours}h {minutes}m"
                     : seconds > 0 ? $"{hours}h {seconds}s"
                     : $"{hours}h";
            }

            if (minutes > 0)
                return seconds > 0 ? $"{minutes}m {seconds}s" : $"{minutes}m";

            return $"{seconds}s";
        }

        /// <summary>
        /// Converts seconds to a string like '_s', '_m _s' if the seconds count is more than 60 and '_h _m _s' if the seconds count is more than 3600.
        /// </summary>
        public static string TextFormat(float time)
        {
            return TextFormat((int)time);
        }
    }
}



/*

How to use:
1. Just call necessary methods.

*/