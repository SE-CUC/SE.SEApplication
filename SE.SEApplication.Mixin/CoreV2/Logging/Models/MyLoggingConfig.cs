using Sandbox.ModAPI.Ingame;
using VRage.Game.ModAPI.Ingame.Utilities;

namespace IngameScript
{
    public class MyLoggingConfig
    {
        private const string SectionName = "Logging";

        public string Outputs { get; set; } = "Echo";
        public string SurfaceBlockName { get; set; } = "";
        public string FlushTrigger { get; set; } = "Immediate";
        public int FlushIntervalSeconds { get; set; } = 1;
        public string LogLevel { get; set; } = "Information";

        public void Load(MyIni iniParser)
        {
            Outputs = iniParser.Get(SectionName, nameof(Outputs)).ToString(Outputs);
            SurfaceBlockName = iniParser.Get(SectionName, nameof(SurfaceBlockName)).ToString(SurfaceBlockName);
            FlushTrigger = iniParser.Get(SectionName, nameof(FlushTrigger)).ToString(FlushTrigger);
            FlushIntervalSeconds = iniParser.Get(SectionName, nameof(FlushIntervalSeconds)).ToInt32(FlushIntervalSeconds);
            LogLevel = iniParser.Get(SectionName, nameof(LogLevel)).ToString(LogLevel);
        }

        public void Save(MyIni iniParser)
        {
            iniParser.Set(SectionName, nameof(Outputs), Outputs);
            iniParser.Set(SectionName, nameof(SurfaceBlockName), SurfaceBlockName);
            iniParser.Set(SectionName, nameof(FlushTrigger), FlushTrigger);
            iniParser.Set(SectionName, nameof(FlushIntervalSeconds), FlushIntervalSeconds);
            iniParser.Set(SectionName, nameof(LogLevel), LogLevel);
        }
    }
}