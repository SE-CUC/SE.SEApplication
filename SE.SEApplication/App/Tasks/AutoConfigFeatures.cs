using System;

namespace IngameScript
{
    [Flags]
    public enum AutoConfigFeatures
    {
        None = 0,
        Logging = 1 << 0,
        Scheduler = 1 << 1,
        All = Logging | Scheduler
    }
}