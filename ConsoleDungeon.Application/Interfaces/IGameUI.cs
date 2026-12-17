namespace ConsoleDungeon.Application.Interfaces
{
    // All player-facing input and output goes through this, so the game logic
    // doesn't depend on System.Console and can be driven by tests.
    public interface IGameUI
    {
        void Clear();
        void Write(string text);
        void WriteLine(string text = "");
        string? ReadLine();
        void WaitForKey();
    }
}
