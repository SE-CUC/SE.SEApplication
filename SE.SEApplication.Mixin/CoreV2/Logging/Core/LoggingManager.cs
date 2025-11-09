using System;
using System.Collections.Generic;

namespace IngameScript
{
    public class LoggingManager : ILoggingManager
    {
        private readonly List<ILogOutput> _outputs = new List<ILogOutput>();
        private readonly Queue<KeyValuePair<LogLevel, string>> _pendingMessages = new Queue<KeyValuePair<LogLevel, string>>();

        public LogLevel Level { get; set; } = LogLevel.Information;

        public void AddOutput(ILogOutput output)
        {
            if (output != null)
            {
                _outputs.Add(output);
            }
        }

        public IEnumerable<ILogOutput> GetOutputs()
        {
            return _outputs;
        }

        public void Log(LogLevel level, string message)
        {
            if (level > Level)
            {
                return;
            }
            _pendingMessages.Enqueue(new KeyValuePair<LogLevel, string>(level, message));
        }

        public void Flush()
        {
            while (_pendingMessages.Count > 0)
            {
                var entry = _pendingMessages.Dequeue();
                var timestamp = DateTime.Now.ToString("HH:mm:ss");
                var formattedMessage = $"[{timestamp}] [{entry.Key.ToString().ToUpper()}] {entry.Value}";

                foreach (var output in _outputs)
                {
                    output.Write(formattedMessage);
                }
            }
        }

        public void Clear()
        {
            foreach (var output in _outputs)
            {
                output.Clear();
            }
        }
    }
}