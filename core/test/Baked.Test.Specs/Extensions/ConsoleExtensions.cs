using Baked.Testing;

namespace Baked.Test;

public static class ConsoleExtensions
{
    static MockConsole? _console;

    public class MockConsole
    {
        readonly TextWriter _realOut = Console.Out;
        readonly TextWriter _realError = Console.Error;
        readonly StringWriter _out = new();
        readonly StringWriter _error = new();

        internal MockConsole()
        {
            Console.SetOut(_out);
            Console.SetError(_error);
        }

        public string Out => _out.ToString();
        public string Error => _error.ToString();

        internal void Restore()
        {
            Console.SetOut(_realOut);
            Console.SetError(_realError);
        }
    }

    extension(Mocker mockMe)
    {
        public MockConsole TheConsole()
        {
            mockMe.RestoreConsole();

            return _console = new();
        }

        public void RestoreConsole()
        {
            _console?.Restore();
            _console = null;
        }
    }
}