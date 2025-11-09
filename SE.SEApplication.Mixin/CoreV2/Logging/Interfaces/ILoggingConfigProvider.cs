using VRage.Game.ModAPI.Ingame.Utilities;

namespace IngameScript
{
    public interface ILoggingConfigProvider
    {
        MyLoggingConfig LoadConfig(MyIni ini);
        void SaveConfig(MyIni ini, MyLoggingConfig config);
    }
}