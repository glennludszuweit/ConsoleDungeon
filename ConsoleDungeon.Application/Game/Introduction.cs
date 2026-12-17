using ConsoleDungeon.Application.Interfaces;

namespace ConsoleDungeon.Application.Game
{
    public class Introduction
    {
        private readonly IGameUI _ui;

        public Introduction(IGameUI ui)
        {
            _ui = ui;
        }

        public void IntroMessage(string name)
        {
            // --- Screen 1: The Gates ---
            _ui.Clear();
            _ui.WriteLine("==========================================");
            _ui.WriteLine("          THE GATES OF BLACKWOOD          ");
            _ui.WriteLine("==========================================");
            _ui.WriteLine();
            _ui.WriteLine("The heavy iron portcullis slams shut behind you, echoing through");
            _ui.WriteLine("the damp, torch-lit stone corridors. The air smells of old dust");
            _ui.WriteLine("and forgotten blood.");
            _ui.WriteLine();
            _ui.WriteLine($"You clutch your weapon, {name}, knowing there is only");
            _ui.WriteLine("one way out: deeper into the dark.");
            _ui.WriteLine();
            _ui.WriteLine("Press any key to continue...");
            _ui.WaitForKey();

            // --- Screen 2: Deeper into the Dark ---
            _ui.Clear();
            _ui.WriteLine("==========================================");
            _ui.WriteLine("            THE FIRST DESCENT             ");
            _ui.WriteLine("==========================================");
            _ui.WriteLine();
            _ui.WriteLine("You descend a cracked spiral staircase, your boots crunching");
            _ui.WriteLine("on loose gravel and shattered bone. Far below, a faint green glow");
            _ui.WriteLine("flickers against the walls, accompanied by the sound of scuttling claws.");
            _ui.WriteLine();
            _ui.WriteLine("Whatever lives down here knows you've arrived.");
            _ui.WriteLine();
            _ui.WriteLine("Press any key to draw your weapon and begin...");
            _ui.WaitForKey();
        }

        public void FirstEncounter()
        {
            _ui.Clear();
            _ui.WriteLine("==========================================");
            _ui.WriteLine("          AMBUSH IN THE SHADOWS           ");
            _ui.WriteLine("==========================================");
            _ui.WriteLine();
            _ui.WriteLine("You step off the staircase into a damp cavern. Suddenly, something");
            _ui.WriteLine("skitters across the stones ahead of you. Out of the shadows, eyes");
            _ui.WriteLine("glowing yellow with malice and hunger, the first of the cavern's");
            _ui.WriteLine("creatures lunges for you!");
            _ui.WriteLine();
            _ui.WriteLine("A shrill screech echoes off the walls as it bares its jagged teeth.");
            _ui.WriteLine();
            _ui.WriteLine("Combat is about to begin...");
            _ui.WriteLine("Press any key to face your first foe...");
            _ui.WaitForKey();
        }
    }
}
