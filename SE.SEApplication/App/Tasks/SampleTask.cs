using System;
using System.Collections;

namespace IngameScript
{
    public class SampleTask
    {
        private readonly ILogProvider _log;

        public SampleTask(ILogProvider log)
        {
            _log = log;
        }

        public IEnumerator Run()
        {
            int count = 0;
            while (true)
            {
                yield return TimeSpan.FromSeconds(5);
                _log.Info($"Scheduled task running. Count: {++count}");
                _log.Debug("This is a debug message from the scheduled task.");
            }
        }
    }
}