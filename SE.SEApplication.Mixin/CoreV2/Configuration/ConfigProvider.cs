using Sandbox.ModAPI.Ingame;
using System;
using System.Collections.Generic;
using VRage.Game.ModAPI.Ingame.Utilities;

namespace IngameScript
{
    public class ConfigProvider : IConfigProvider
    {
        private readonly Program _program;
        private readonly MyIni _ini = new MyIni();
        private readonly Dictionary<string, Dictionary<string, object>> _defaults = new Dictionary<string, Dictionary<string, object>>();

        public ConfigProvider(Program program)
        {
            _program = program;
        }

        public bool Load()
        {
            MyIniParseResult result;
            if (!_ini.TryParse(_program.Me.CustomData, out result))
            {
                return false;
            }
            return true;
        }

        public void SaveDefault()
        {
            var ini = new MyIni();
            foreach(var section in _defaults)
            {
                foreach(var key in section.Value)
                {
                    ini.Set(section.Key, key.Key, key.Value.ToString());
                }
            }
            _program.Me.CustomData = ini.ToString();
        }

        public T Get<T>(string section, string key, T defaultValue = default(T))
        {
            var value = _ini.Get(section, key);
            if (value.IsEmpty)
            {
                return defaultValue;
            }
            
            try
            {
                if (typeof(T) == typeof(string)) return (T)(object)value.ToString(defaultValue as string);
                if (typeof(T) == typeof(int)) return (T)(object)value.ToInt32(Convert.ToInt32(defaultValue));
                if (typeof(T) == typeof(float)) return (T)(object)value.ToSingle(Convert.ToSingle(defaultValue));
                if (typeof(T) == typeof(bool)) return (T)(object)value.ToBoolean(Convert.ToBoolean(defaultValue));
                // Removed typeof(T).IsEnum check as it is prohibited.
                // Enum parsing must be handled manually by the consumer (e.g., Get<string> then Enum.Parse).
            }
            catch
            {
                return defaultValue;
            }

            return defaultValue;
        }

        public void Set(string section, string key, object value)
        {
            if (!_defaults.ContainsKey(section))
            {
                _defaults[section] = new Dictionary<string, object>();
            }
            _defaults[section][key] = value;
        }
    }
}
