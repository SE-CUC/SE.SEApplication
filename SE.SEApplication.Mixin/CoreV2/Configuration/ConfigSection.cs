using System;

namespace IngameScript
{
    public class ConfigSection<T> : IConfig<T> where T : new()
    {
        private readonly Func<IConfigProvider, string, T> _configFactory;
        private readonly IConfigProvider _configProvider;
        private readonly string _sectionName;
        private T _value;

        public T Value
        {
            get
            {
                if (_value == null)
                {
                    _value = _configFactory(_configProvider, _sectionName);
                }
                return _value;
            }
        }

        public ConfigSection(IConfigProvider configProvider, string sectionName, Func<IConfigProvider, string, T> configFactory)
        {
            _configProvider = configProvider;
            _sectionName = sectionName;
            _configFactory = configFactory;
        }
    }
}