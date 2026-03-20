using System;
using System.Collections.Generic;

namespace PoolBoyIndustries
{
    public static class Utility
    {
        /*////////////////////////////////////////////////////////////////////
         * M E M B E R   M E T H O D S
         *\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
         */

        public static int GetRandomTemp()
        {
            Random randomTemperature = new Random();
            return randomTemperature.Next(98, 105);
        }

        public static string PoolIdToPoolLabel(int poolIdNumber)
        {
            Dictionary<int, string> idToLabel = new Dictionary<int, string>();
            idToLabel.Add(1, "A");
            idToLabel.Add(2, "B");
            idToLabel.Add(3, "C");
            idToLabel.Add(4, "D");
            idToLabel.Add(5, "E");
            idToLabel.Add(6, "F");
            idToLabel.Add(7, "G");

            idToLabel.TryGetValue(poolIdNumber, out string label);
            return label;
        }

    } // end class Utility
}
