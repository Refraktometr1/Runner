using System;
using System.Collections.Generic;

namespace CodeBase.Logic
{
    internal static class TestCourse
    {
        internal enum Kind { Coin, Barricade, Finish }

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

        public static int Count => Routes.Length;

        // Ordered by distance so only the stretch of road near the car needs to be active.
        public static IEnumerable<Placement> Layout(int level)
        {
            if (level < 1 || level > Count)
                throw new ArgumentOutOfRangeException(nameof(level));

            var route = Routes[level - 1];
            int lane = 0;
            foreach (var coin in Trail(lane, 95))
                yield return coin;

            for (int i = 0; i < route.lanes.Length; i++)
            {
                int distance = route.first + i * route.interval;
                int next = route.lanes[i];
                foreach (var coin in Trail(next, distance))
                    yield return coin;

                yield return new Placement(Kind.Barricade, lane, distance);
                // The lane numbers sum to zero. Close the remaining lane at harder gates.
                if ((level == 2 && i % 3 == 2) || (level == 3 && i % 2 == 1))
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
