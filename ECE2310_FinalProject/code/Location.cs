namespace PoolBoyIndustries
{
    public class Location
    {
        /*////////////////////////////////////////////////////////////////////
         * D A T A   M E M B E R S
         *\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
         */
        int x_Coordinate;
        int y_Coordinate;

        /*////////////////////////////////////////////////////////////////////
         * C O N S T R U C T O R S
         *\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
         */
        public Location()
        {
            x_Coordinate = 0;
            y_Coordinate = 0;
        }

        public Location(int x_Coordinate, int y_Coordinate)
        {
            this.x_Coordinate = x_Coordinate;
            this.y_Coordinate = y_Coordinate;
        }

        /*////////////////////////////////////////////////////////////////////
         * P R O P E R T I E S
         *\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
         */
        public int X_Coordinate
        {
            get => x_Coordinate;
            set => x_Coordinate = value;
        }

        public int Y_Coordinate
        {
            get => y_Coordinate;
            set => y_Coordinate = value;
        }

        /*////////////////////////////////////////////////////////////////////
         * M E M B E R   M E T H O D S
         *\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
         */
        public override string ToString()
        {
            return $"X-Coordinate: {x_Coordinate}\n" +
                   $"Y-Coordinate: {y_Coordinate}\n";
        }

        // D E S T R U C T O R
        ~Location() { }

    } // end class Location
}
