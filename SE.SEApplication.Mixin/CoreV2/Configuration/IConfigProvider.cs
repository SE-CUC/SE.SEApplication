namespace IngameScript
{
    public partial interface IMyAppProvider
    {
        IConfigProvider Config { get; }
    }

    public interface IConfigProvider
    {
        bool Load();

        void SaveDefault();

        T Get<T>(string section, string key, T defaultValue = default(T));

        void Set(string section, string key, object value);
    }
}