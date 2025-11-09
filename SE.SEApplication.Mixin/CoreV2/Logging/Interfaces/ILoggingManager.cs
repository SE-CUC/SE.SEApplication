using System.Collections.Generic;

namespace IngameScript
{
    public interface ILoggingManager
    {
        LogLevel Level { get; set; }
        void AddOutput(ILogOutput output);
        IEnumerable<ILogOutput> GetOutputs();
        void Log(LogLevel level, string message);
        void Flush();
        void Clear();
    }
}