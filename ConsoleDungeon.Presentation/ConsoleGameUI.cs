using ConsoleDungeon.Application.Interfaces;

namespace ConsoleDungeon.Presentation
{
    // IGameUI backed by the real terminal
    public class ConsoleGameUI : IGameUI
    {
        // Clearing fails when output is redirected (piped to a file or another program)
        public void Clear()
        {
            if (!Console.IsOutputRedirected) Console.Clear();
        }

        public void Write(string text) => Console.Write(text);
        public void WriteLine(string text = "") => Console.WriteLine(text);
        public string? ReadLine() => Console.ReadLine();

        // ReadKey needs a real keyboard; with redirected input, consume a line instead
        public void WaitForKey()
        {
            if (Console.IsInputRedirected) Console.ReadLine();
            else Console.ReadKey(intercept: true);
        }
    }
}
