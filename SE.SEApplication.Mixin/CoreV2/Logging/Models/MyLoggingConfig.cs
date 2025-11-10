using Sandbox.ModAPI.Ingame;

namespace IngameScript
{
    public class MyLoggingConfig
    {
        public const string SectionName = "Logging";

        public string Outputs { get; set; } = "Echo";
        public string SurfaceBlockName { get; set; } = "";
        public string FlushTrigger { get; set; } = "Immediate";
        public int FlushIntervalSeconds { get; set; } = 1;
        public string LogLevel { get; set; } = "Information";

        public void Load(IConfigProvider provider)
        {
            Outputs = provider.Get(SectionName, nameof(Outputs), Outputs);
            SurfaceBlockName = provider.Get(SectionName, nameof(SurfaceBlockName), SurfaceBlockName);
            FlushTrigger = provider.Get(SectionName, nameof(FlushTrigger), FlushTrigger);
            FlushIntervalSeconds = provider.Get(SectionName, nameof(FlushIntervalSeconds), FlushIntervalSeconds);
            LogLevel = provider.Get(SectionName, nameof(LogLevel), LogLevel);
        }

        public void Save(IConfigProvider provider)
        {
            provider.Set(SectionName, nameof(Outputs), Outputs);
            provider.Set(SectionName, nameof(SurfaceBlockName), SurfaceBlockName);
            provider.Set(SectionName, nameof(FlushTrigger), FlushTrigger);
            provider.Set(SectionName, nameof(FlushIntervalSeconds), FlushIntervalSeconds);
            provider.Set(SectionName, nameof(LogLevel), LogLevel);
        }
    }
}