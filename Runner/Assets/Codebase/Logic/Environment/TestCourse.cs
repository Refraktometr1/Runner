using System;
using System.Collections.Generic;
using Codebase.Data;

namespace CodeBase.Logic
{
    internal static class TestCourse
    {
        internal enum Kind { Coin, Barricade, Finish, Traffic, Truck }

        internal readonly struct Placement
        {
            public readonly Kind Type;
            public readonly int Lane;
            public readonly int Distance;

            public Placement(Kind type, int lane, int distance)
            {
                Type = type;
                Lane = lane;
                Distance = distance;
            }
        }

        // Distances in world units. Each successive coin trail is one tap away.
        private static readonly (int finish, int first, int interval, int[] lanes)[] Routes =
        {
            (1750, 300, 200, new[] { -1, 0, 1, 0, -1, 0, 1 }),
            (2000, 275, 150, new[] { 1, 0, -1, 0, 1, 0, 1, 0, -1, 0, -1 }),
            (2250, 250, 115, new[] { -1, 0, -1, 0, 1, 0, 1, 0, -1, 0, 1, 0, -1, 0, -1, 0, 1 })
        };

        public static int Count => Campaign.Count;

        private static (int finish, int first, int interval, int[] lanes) Route(int level)
        {
            if (level <= Routes.Length) return Routes[level - 1];
            int finish = 50 * StageCatalog.Seconds[level - 1];
            int interval = 146 - 5 * level;
            int first = 225;
            int turns = (finish - first - 140) / interval + 1;
            var lanes = new int[turns];
            var sequence = new Random(401 * level);
            for (int i = 0; i < turns; i += 2)
                lanes[i] = sequence.Next(2) == 0 ? -1 : 1;
            return (finish, first, interval, lanes);
        }

        private static Kind Hazard(int level, int gate)
        {
            if (level >= 9 && gate % 3 == 0) return Kind.Truck;
            if (level >= 5 && gate % 4 != 2) return Kind.Traffic;
            return Kind.Barricade;
        }

        // Ordered by distance so only the stretch of road near the car needs to be active.
        public static IEnumerable<Placement> Layout(int level)
        {
            if (level < 1 || level > Count)
                throw new ArgumentOutOfRangeException(nameof(level));

            var route = Route(level);
            int lane = 0;
            foreach (var coin in Trail(lane, 95))
                yield return coin;

            for (int i = 0; i < route.lanes.Length; i++)
            {
                int distance = route.first + i * route.interval;
                int next = route.lanes[i];
                foreach (var coin in Trail(next, distance))
                    yield return coin;

                yield return new Placement(Hazard(level, i), lane, distance);
                // The lane numbers sum to zero. Close the remaining lane at harder gates.
                if ((level == 2 && i % 3 == 2) || (level >= 3 && (i % 2 == 1 || level >= 13)))
                    yield return new Placement(Kind.Barricade, -lane - next, distance);
                lane = next;
            }

            foreach (var coin in Trail(lane, route.finish - 45))
                yield return coin;
            yield return new Placement(Kind.Finish, 0, route.finish);
        }

        private static IEnumerable<Placement> Trail(int lane, int end)
        {
            for (int z = end - 40; z <= end; z += 10)
                yield return new Placement(Kind.Coin, lane, z);
        }
    }
}
