using System;
using UnityEngine;

namespace Codebase.Data
{
    [Serializable]
    public class PlayerProgress
    {
        public PlayerProgress(string levelName)
        {
            WorldData = new WorldData(levelName);
        }

        public int SelectedCar = 1;
        public Campaign Campaign = new Campaign();
        public WorldData WorldData;
    }

    [Serializable]
    public class WorldData
    {
        public WorldData(string levelName)
        {
            LevelName = levelName;
        }

        public Vector3 PositionOnLevel;
        public string LevelName;
    }
}
