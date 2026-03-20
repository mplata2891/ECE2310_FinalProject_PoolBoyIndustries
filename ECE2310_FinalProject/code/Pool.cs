namespace PoolBoyIndustries
{
    public class Pool
    {
        /*////////////////////////////////////////////////////////////////////
         * D A T A   M E M B E R S
         *\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
         */
        static int poolCount = 0;
        Location location;
        Temperature temperature;
        int idNumber;

        /*////////////////////////////////////////////////////////////////////
         * C O N S T R U C T O R S
         *\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
         */
        public Pool()
        {
            location = new Location();
            temperature = new Temperature();
            idNumber = ++poolCount;
        }

        public Pool(int x_Coordinate, int y_Coordinate, int degree, string scale)
        {
            location = new Location(x_Coordinate, y_Coordinate);
            temperature = new Temperature(degree, scale);
            this.idNumber = ++poolCount;
        }

        /*////////////////////////////////////////////////////////////////////
         * P R O P E R T I E S
         *\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
         */
        public int PoolCount
        {
            get => poolCount;
        }

        public Location Location
        {
            get => location;
            set => location = value;
        }

        public Temperature Temperature
        {
            get => temperature;
            set => temperature = value;
        }

        public int IdNumber
        {
            get => idNumber;
        }

        /*////////////////////////////////////////////////////////////////////
         * M E M B E R   M E T H O D S
         *\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
         */
        public override string ToString()
        {
            return $"Pool: {Utility.PoolIdToPoolLabel(idNumber)}\n" +
                   location.ToString() + temperature.ToString();
        }

        // D E S T R U C T O R
        ~Pool() { }

    } // end class Pool
}
