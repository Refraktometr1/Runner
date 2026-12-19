using System;

namespace Codebase.Data
{
    [Serializable]
    public sealed class Campaign
    {
        public const int Count = 16;
        public const int Finish = 1, Collector = 2, Clean = 4;
        public int[] Awards = new int[Count];

        public void Normalize()
        {
            if (Awards == null || Awards.Length != Count) Array.Resize(ref Awards, Count);
            for (int i = 0; i < Count; i++)
                Awards[i] = (Awards[i] & Finish) == 0 ? 0 : Awards[i] & 7;
        }

        public int Stars
        {
            get
            {
                int total = 0;
                foreach (int flags in Awards) total += Score(flags);
                return total;
            }
        }

        public int Next
        {
            get
            {
                int level = 1;
                while (level < Count && Completed(level)) level++;
                return level;
            }
        }

        public static int Score(int flags) => (flags & 1) + ((flags >> 1) & 1) + ((flags >> 2) & 1);

        public bool Completed(int level) =>
            level >= 1 && level <= Count && (Awards[level - 1] & Finish) != 0;

        public bool Open(int level) => level >= 1 && level <= Next;

        public int Complete(int level, int collected, int available, bool tookDamage)
        {
            if (!Open(level)) throw new ArgumentOutOfRangeException(nameof(level));
            int earned = Finish;
            if (available > 0 && 10L * collected >= 7L * available) earned |= Collector;
            if (!tookDamage) earned |= Clean;
            Awards[level - 1] |= earned;
            return earned;
        }
    }
}
