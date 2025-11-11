using System;
using System.Collections.Generic;

namespace IngameScript
{
    public class CommandFlushTrigger : ILoggingTrigger
    {
        private readonly string _commandName;
        private ILoggingManager _loggingManager;
        private ICommandProvider _commandProvider;

        public CommandFlushTrigger(string commandName = "flush-logs")
        {
            _commandName = commandName;
        }

        public void Attach(ILoggingManager manager, ISchedulerProviderV2 scheduler, ICommandProvider commands)
        {
            _loggingManager = manager;
            _commandProvider = commands;
            _commandProvider.AddCommand(_commandName, "Flushes all pending log messages to outputs.", (args) => _loggingManager?.Flush());
        }

        public void Detach()
        {
            _commandProvider?.RemoveCommand(_commandName);
            _loggingManager = null;
            _commandProvider = null;
        }

        public void Dispose()
        {
            Detach();
        }
    }
}