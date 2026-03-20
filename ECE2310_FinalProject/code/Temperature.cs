namespace PoolBoyIndustries
{
    public class Temperature
    {
        /*////////////////////////////////////////////////////////////////////
         * D A T A   M E M B E R S
         *\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
         */
        int degree;
        string scale;

        /*////////////////////////////////////////////////////////////////////
         * C O N S T R U C T O R S
         *\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
         */
        public Temperature()
        {
            degree = 87;
            scale = "F";
        }

        public Temperature(int degree, string scale)
        {
            this.degree = degree;
            this.scale = scale;
        }

        /*////////////////////////////////////////////////////////////////////
         * P R O P E R T I E S
         *\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
         */
        public int Degree
        {
            get => degree;
            set => degree = value;
        }

        public string Scale
        {
            get => scale;
            set => scale = value;
        }

        /*////////////////////////////////////////////////////////////////////
         * M E M B E R   M E T H O D S
         *\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
         */
        public override string ToString()
        {
            return $"Degree: {degree}\n" +
                   $"Scale {scale}\n";
        }

        // D E S T R U C T O R
        ~Temperature() { }

    } // end class Temperature
}
