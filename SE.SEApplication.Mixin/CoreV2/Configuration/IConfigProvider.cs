namespace IngameScript
{
    public partial interface IMyAppProvider
    {
        IConfigProvider Config { get; }
    }

    public interface IConfigProvider
    {
        // Load configuration from CustomData
        bool Load();

        // Save a default/template configuration to CustomData
        void SaveDefault();

        // Get a value from a specific section and key
        T Get<T>(string section, string key, T defaultValue = default(T));

        // Set a value (in memory, before saving)
        void Set(string section, string key, object value);
    }
}