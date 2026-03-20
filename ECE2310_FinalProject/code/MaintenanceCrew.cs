using System;
using System.Collections.Generic;

namespace PoolBoyIndustries
{
    class MaintenanceCrew
    {
        /*////////////////////////////////////////////////////////////////////
         * D A T A   M E M B E R S
         *\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
         */
        List<Pool> servicedPools;
        Location nextPoolLocation;

        /*////////////////////////////////////////////////////////////////////
         * C O N S T R U C T O R S
         *\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
         */
        public MaintenanceCrew()
        {
            servicedPools = new List<Pool>();
            nextPoolLocation = new Location();
        }

        /*////////////////////////////////////////////////////////////////////
         * P R O P E R T I E S
         *\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
         */
        public List<Pool> ServicedPools
        {
            get => servicedPools;
            set => servicedPools = value;
        }

        public Location NextPoolLocation
        {
            get => nextPoolLocation;
            set => nextPoolLocation = value;
        }

        /*////////////////////////////////////////////////////////////////////
         * M E M B E R   M E T H O D S
         *\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
         */

        /// <summary>
        /// Finds the nearest unserviced pool using Euclidean distance and
        /// updates NextPoolLocation accordingly. On the first call it measures
        /// from the origin (maintenance room); on subsequent calls it measures
        /// from the last serviced pool.
        /// </summary>
        public void MoveToNextPool(Pool[] pools)
        {
            // Distance to the coordinate furthest from origin (14, 10)
            const double MAX_DISTANCE = 17.205;
            double distance, distanceToNextPool = MAX_DISTANCE;

            // Find the first pool to service (no pools serviced yet)
            if (servicedPools.Count == 0)
            {
                Location origin = new Location();
                for (int pool = 0; pool < pools.Length; pool++)
                {
                    distance = FindDistance(origin, pools[pool].Location);
                    if (distance < distanceToNextPool)
                    {
                        distanceToNextPool = distance;
                        nextPoolLocation = pools[pool].Location;
                    }
                }
            }
            else
            {
                Location currentPoolLocation =
                    servicedPools[(servicedPools.Count - 1)].Location;

                for (int pool = 0; pool < pools.Length; pool++)
                {
                    if (!servicedPools.Contains(pools[pool]))
                    {
                        distance = FindDistance(currentPoolLocation, pools[pool].Location);
                        if (distance < distanceToNextPool)
                        {
                            distanceToNextPool = distance;
                            nextPoolLocation = pools[pool].Location;
                        }
                    }
                }
            } // end if-else

        } // end MoveToNextPool

        private double FindDistance(Location currentPoolLocation,
                                    Location nextPoolLocation)
        {
            double x2_x1 =
                nextPoolLocation.X_Coordinate - currentPoolLocation.X_Coordinate;
            double y2_y1 =
                nextPoolLocation.Y_Coordinate - currentPoolLocation.Y_Coordinate;
            double radicand =
                Math.Pow(x2_x1, 2) + Math.Pow(y2_y1, 2);

            return Math.Sqrt(radicand);
        }

        public void SetNewTemperature(ref Pool[] pools)
        {
            Random randomTemp = new Random();
            foreach (Pool communityPool in pools)
                if (communityPool.Location == nextPoolLocation)
                    communityPool.Temperature.Degree = randomTemp.Next(98, 105);
        }

        public void UpdateServicedPoolsList(Pool[] pools)
        {
            foreach (Pool communityPool in pools)
                if (communityPool.Location == nextPoolLocation)
                    servicedPools.Add(communityPool);
        }

        public void ClearServicePoolsList()
        {
            servicedPools.Clear();
        }

        public void ReturnToMaintenanceRoom()
        {
            const int ORIGIN = 0;
            nextPoolLocation.X_Coordinate = ORIGIN;
            nextPoolLocation.Y_Coordinate = ORIGIN;
        }

        public override string ToString()
        {
            return nextPoolLocation.ToString() +
                   servicedPools.ToString() + "\n";
        }

        // D E S T R U C T O R
        ~MaintenanceCrew() { }

    } // end class MaintenanceCrew
}
