using System;
using System.Collections.Generic;
using System.Text;
using VRage.Game.ModAPI.Ingame.Utilities;


namespace IngameScript
{
    public class LogProvider : ILogProvider, IDisposable
    {
        private readonly ILoggingManager _loggingManager;
        private readonly ILoggingConfigProvider _loggingConfigProvider;
        private readonly Program _program;
        private readonly ISchedulerProviderV2 _schedulerProvider;
        private readonly ICommandProvider _commandProvider;

        private ILoggingTrigger _activeTrigger;
        private MyLoggingConfig _currentLoggingConfig;

        public LogProvider(ILoggingManager loggingManager, ILoggingConfigProvider loggingConfigProvider, Program program, ISchedulerProviderV2 schedulerProvider, ICommandProvider commandProvider)
        {
            _loggingManager = loggingManager;
            _loggingConfigProvider = loggingConfigProvider;
            _program = program;
            _schedulerProvider = schedulerProvider;
            _commandProvider = commandProvider;
        }

        public void Initialize()
        {
            if (_loggingManager.GetOutputs() == null || !Any(_loggingManager.GetOutputs()))
            {
                _loggingManager.AddOutput(new EchoOutput(_program));
            }

            MyIni ini = new MyIni();
            _program.Me.CustomData = ini.ToString();
            _currentLoggingConfig = _loggingConfigProvider.LoadConfig(ini);

            var configuredLevel = _currentLoggingConfig.LogLevel;
            LogLevel level;
            if (!string.IsNullOrEmpty(configuredLevel) && Enum.TryParse(configuredLevel, true, out level))
            {
                _loggingManager.Level = level;
                Info($"Logging level set to '{_loggingManager.Level}' from configuration.");
            }
            else
            {
                Info($"Logging level defaulted to '{_loggingManager.Level}'.");
            }

            if (_activeTrigger == null)
            {
                SetFlushTrigger(new ImmediateFlushTrigger());
            }
        }

        public void AddOutput(ILogOutput output)
        {
            _loggingManager.AddOutput(output);
        }

        public void SetFlushTrigger(ILoggingTrigger trigger)
        {
            _activeTrigger?.Detach();
            _activeTrigger?.Dispose();

            _activeTrigger = trigger;

            if (_activeTrigger != null)
            {
                _activeTrigger.Attach(_loggingManager, _schedulerProvider, _commandProvider);
            }
        }

        public void Error(string message)
        {
            _loggingManager.Log(LogLevel.Error, message);
        }

        public void Error(Exception e, string message = "")
        {
            var sb = new StringBuilder();
            if (!string.IsNullOrEmpty(message))
            {
                sb.Append(message).Append(": ");
            }
            sb.Append(e.Message);
            sb.Append("\n").Append(e.StackTrace);
            _loggingManager.Log(LogLevel.Error, sb.ToString());
        }

        public void Info(string message)
        {
            _loggingManager.Log(LogLevel.Information, message);
        }

        public void Debug(string message)
        {
            _loggingManager.Log(LogLevel.Debug, message);
        }

        public void Dispose()
        {
            _loggingManager.Flush();
            _activeTrigger?.Dispose();
        }

        private bool Any(IEnumerable<ILogOutput> source)
        {
            if (source == null) return false;
            using (var enumerator = source.GetEnumerator())
            {
                return enumerator.MoveNext();
            }
        }
    }
}