using Sandbox.ModAPI.Ingame;
using VRage.Game.ModAPI.Ingame;
using VRage.Game.ModAPI.Ingame.Utilities;

namespace IngameScript
{
    public class LoggingConfigProvider : ILoggingConfigProvider
    {
        private const string SECTION_NAME = "Logging";

        public MyLoggingConfig LoadConfig(MyIni ini)
        {
            var config = new MyLoggingConfig();

            config.Outputs =                ini.Get(SECTION_NAME, nameof(MyLoggingConfig.Outputs)).ToString(config.Outputs);
            config.SurfaceBlockName =       ini.Get(SECTION_NAME, nameof(MyLoggingConfig.SurfaceBlockName)).ToString(config.SurfaceBlockName);
            config.FlushTrigger =           ini.Get(SECTION_NAME, nameof(MyLoggingConfig.FlushTrigger)).ToString(config.FlushTrigger);
            config.FlushIntervalSeconds =   ini.Get(SECTION_NAME, nameof(MyLoggingConfig.FlushIntervalSeconds)).ToInt32(config.FlushIntervalSeconds);
            config.LogLevel =               ini.Get(SECTION_NAME, nameof(MyLoggingConfig.LogLevel)).ToString(config.LogLevel);

            return config;
        }

        public void SaveConfig(MyIni ini, MyLoggingConfig config)
        {
            ini.Set(SECTION_NAME, nameof(MyLoggingConfig.Outputs), config.Outputs);
            ini.Set(SECTION_NAME, nameof(MyLoggingConfig.SurfaceBlockName), config.SurfaceBlockName);
            ini.Set(SECTION_NAME, nameof(MyLoggingConfig.FlushTrigger), config.FlushTrigger);
            ini.Set(SECTION_NAME, nameof(MyLoggingConfig.FlushIntervalSeconds), config.FlushIntervalSeconds);
            ini.Set(SECTION_NAME, nameof(MyLoggingConfig.LogLevel), config.LogLevel);
        }
    }
}