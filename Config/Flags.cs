namespace CMaker5.Config
{
    public class Flags
    {
        private static bool _d1;
        private static bool _d2;
        private static bool _d3;
        private static bool _d4;
        private static bool _d5;

        public static bool D1
        {
            get { return _d1; }
            set { _d1 = value; }
        }

        public static bool D2
        {
            get { return _d2; }
            set { _d2 = value; }
        }

        public static bool D3
        {
            get { return _d3; }
            set { _d3 = value; }
        }

        public static bool D4
        {
            get { return _d4; }
            set { _d4 = value; }
        }

        public static bool D5
        {
            get { return _d5; }
            set { _d5 = value; }
        }
    }
}