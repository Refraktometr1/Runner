namespace Codebase.Data
{
    public static class TravelJournal
    {
        // Two short captions per stop. The route can keep its artwork when the final script arrives.
        private static readonly string[,] Pages =
        {
            { "The streetlights were still on when I left.", "For once, I let the last turn home go by." },
            { "The hill smelled of apples and rain.", "At the top, I could see the whole town in the mirror." },
            { "I used to know every shortcut here.", "Today I took the longest street I could find." },
            { "The last few houses stood a little farther apart.", "Then the radio lost the only station I knew." },
            { "Out in the fields, I tried to sing the rest of the song.", "I could remember the tune. The words took longer." },
            { "I counted the turns of a windmill at the bend.", "Three slow beats, then a fourth. That was the rhythm." },
            { "Across the lake, a strip of sunlight moved with me.", "I rolled the window down to hear the water." },
            { "The wheels struck each joint of the old bridge.", "For a few seconds I had the whole song back." },
            { "The ramp lifted me above the fields.", "Ahead, the traffic was already three lanes deep." },
            { "A line of trucks hid the horizon.", "Between two of them I caught a flash of glass." },
            { "Every passing car took a little of the wind with it.", "Through the gap I saw the first tall buildings." },
            { "The last exit curled back toward the valley.", "I stayed with the traffic and watched the sign get small." },
            { "Every window in the city caught the same piece of sun.", "I had to shade my eyes to find the road." },
            { "The west side was full of music.", "At a red light, somebody whistled a familiar tune." },
            { "The sun slipped behind the rooftops.", "One by one, the lamps picked up the beat." },
            { "I parked where I could see all the lights.", "This time, when I sang it, I knew every word." }
        };

        public static string Caption(int level, int panel) => Pages[level-1,panel];
    }
}
