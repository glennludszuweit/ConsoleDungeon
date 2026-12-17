using System.Text;
using ConsoleDungeon.Application.Interfaces;

namespace ConsoleDungeon.Tests.Fakes
{
    // Feeds pre-written answers to the game and records everything it prints
    public class ScriptedUI : IGameUI
    {
        private readonly Queue<string> _inputs;
        private readonly StringBuilder _output = new();

        public ScriptedUI(params string[] inputs)
        {
            _inputs = new Queue<string>(inputs);
        }

        public string Output => _output.ToString();

        public void Clear() { }
        public void Write(string text) => _output.Append(text);
        public void WriteLine(string text = "") => _output.AppendLine(text);
        public void WaitForKey() { }

        // Failing loudly beats hanging forever when a test runs out of answers
        public string? ReadLine() => _inputs.Count > 0
            ? _inputs.Dequeue()
            : throw new InvalidOperationException("The game asked for more input than the test scripted.");
    }
}
