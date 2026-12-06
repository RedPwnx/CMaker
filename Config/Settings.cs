namespace CMaker5.Config
{
    public class Configuration
    {

        public class general
        {
            public static string mdhash { get; set; } = "6f8fb7a6aae14211891800899686c0a1";
            public static int countLogin { get; set; }
            public static string AntiDBG { get; } = "966x";

        }
        public enum Debuggers
        {
            x64Dbg,
            DnSpy,
            Others
        }

    }

}
