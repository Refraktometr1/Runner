namespace Codebase.Data
{
    public static class StageCatalog
    {
        public static readonly string[] Districts = { "Suburbs", "Countryside", "Highway", "Sunset City" };
        public static readonly string[] Names =
        {
            "First light", "Orchard Hill", "Back streets", "Town line",
            "Open fields", "Windmill bend", "Lake road", "Old viaduct",
            "On the ramp", "Freight lane", "Slipstream", "Last exit",
            "Golden hour", "West End", "Afterglow", "City lights"
        };
        public static readonly int[] Seconds =
            { 35, 40, 45, 55, 60, 63, 67, 70, 72, 74, 77, 80, 82, 88, 94, 100 };

        public static int Chapter(int level) => (level - 1) / 4;
    }
}
