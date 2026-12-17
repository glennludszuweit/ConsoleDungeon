using ConsoleDungeon.Application.Interfaces;

namespace ConsoleDungeon.Presentation
{
    // IGameUI backed by the real terminal
    public class ConsoleGameUI : IGameUI
    {
        public void Clear() => Console.Clear();
        public void Write(string text) => Console.Write(text);
        public void WriteLine(string text = "") => Console.WriteLine(text);
        public string? ReadLine() => Console.ReadLine();
        public void WaitForKey() => Console.ReadKey(intercept: true);
    }
}
