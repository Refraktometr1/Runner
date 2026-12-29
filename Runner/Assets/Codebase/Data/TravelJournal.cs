namespace Codebase.Data
{
    public static class TravelJournal
    {
        public const string Title = "Milo & Pip – One More Verse";
        private const string Milo = "Milo";
        private const string Pip = "Pip";

        private static readonly (string Speaker, string Words)[] Pages =
        {
            // Suburbs
            ( Pip, "Moving day, Milo! City by sunset?" ),
            ( Milo, "One suitcase, one chick, three detours. Hop in!" ),
            ( Milo, "First stop, apples for the road." ),
            ( Pip, "I can still see our garden fence in the mirror." ),
            ( Milo, "Next stop, the street where we met!" ),
            ( Pip, "And stop three is... my old house again?" ),
            ( Pip, "Who’ll sing over the fence to you tomorrow?" ),
            ( Milo, "Turn it up, Pip! They’re playing our song." ),

            // Countryside
            ( Milo, "Two little windows, one patch of sky..." ),
            ( Pip, "You stopped. You always belt out the last line." ),
            ( Milo, "I don’t much like how it ends." ),
            ( Pip, "Let’s try a new beat. Swish, swish, swish!" ),
            ( Pip, "Look, two skies! Which one do you want?" ),
            ( Milo, "The wobbly one. It’s got boats in it." ),
            ( Milo, "Clack, clack, clack! The bridge is joining in." ),
            ( Pip, "Two little windows, one patch of sky..." ),

            // Highway
            ( Pip, "Can you see my new building yet?" ),
            ( Milo, "Does it have brake lights?" ),
            ( Milo, "My whole view’s a big pink truck." ),
            ( Pip, "There! By the tower with the shiny tip!" ),
            ( Pip, "I’ll hang a yellow scarf in my window." ),
            ( Milo, "I can’t see that far from our fence, Pip." ),
            ( Milo, "Last exit home. We could go round again." ),
            ( Pip, "Milo, is that why we took all those detours?" ),

            // Sunset City
            ( Milo, "I can’t sing goodbye to my best friend." ),
            ( Pip, "Good. I never liked that line either." ),
            ( Pip, "Even the band on the corner knows our song!" ),
            ( Milo, "That bird just whistled a different ending." ),
            ( Milo, "Call me at sunrise. Just like at the fence." ),
            ( Pip, "You start. I’ve got a new last line." ),
            ( Milo, "Two little windows, one patch of sky..." ),
            ( Pip, "I’ll sing good morning instead of goodbye." )
        };

        public static string Speaker(int level, int panel) => Pages[(level-1)*2+panel].Speaker;

        public static string Caption(int level, int panel) => Pages[(level-1)*2+panel].Words;
    }
}
