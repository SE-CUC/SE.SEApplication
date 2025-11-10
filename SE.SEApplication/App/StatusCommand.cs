using System;
using System.Collections.Generic;

namespace IngameScript
{
    public class StatusCommand : ICommand
    {
        private readonly ILogProvider _log;
        private readonly IConfig<MyLoggingConfig> _config;

        public string Name => "status";
        public string Description => "Displays current status.";
        public Action<List<string>> Action { get; }

        public StatusCommand(ILogProvider log, IConfig<MyLoggingConfig> config)
        {
            _log = log;
            _config = config;
            Action = (args) =>
            {
                _log.Info("Application is running smoothly.");
                _log.Debug($"Current log level: {_config.Value.LogLevel}");
            };
        }
    }
}
