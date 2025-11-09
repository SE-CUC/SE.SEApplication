using System;

namespace IngameScript
{
    public class EchoOutput : ILogOutput
    {
        private readonly Action<string> _echo;

        public EchoOutput(Program program)
        {
            _echo = program.Echo;
        }

        public void Write(string message)
        {
            _echo(message);
        }

        public void Clear()
        {
            // Echo cannot be cleared directly in the same way a text surface can.
            // Each run of the program clears the previous output.
        }
    }
}