using UnityEngine;

namespace CodeBase.Infrastructure.Services.SaveLoad
{
    internal static class DriveOptions
    {
        public static int Music { get; private set; }
        public static int Effects { get; private set; }
        public static int FrameRate { get; private set; }

        public static void Load()
        {
            Music = Mathf.Clamp(PlayerPrefs.GetInt("Runner.Music",3),0,4);
            Effects = Mathf.Clamp(PlayerPrefs.GetInt("Runner.Effects",3),0,4);
            int memory = SystemInfo.systemMemorySize;
            int target = memory > 0 && memory <= 3072 ? 30 : 60;
            FrameRate = PlayerPrefs.GetInt("Runner.FrameRate",target) == 30 ? 30 : 60;
            Apply();
        }

        public static void Set(int music, int effects, int fps)
        {
            Music = Mathf.Clamp(music,0,4);
            Effects = Mathf.Clamp(effects,0,4);
            FrameRate = fps == 30 ? 30 : 60;
            PlayerPrefs.SetInt("Runner.Music",Music);
            PlayerPrefs.SetInt("Runner.Effects",Effects);
            PlayerPrefs.SetInt("Runner.FrameRate",FrameRate);
            PlayerPrefs.Save();
            Apply();
        }

        private static void Apply()
        {
            if (Application.isMobilePlatform) Application.targetFrameRate = FrameRate;
        }
    }
}
