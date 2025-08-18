using Sandbox.ModAPI.Ingame;
using System;

namespace IngameScript
{
    public interface ISEApplication
    {
        IServiceProvider Services { get; }
        void Run(string argument, UpdateType updateSource);
        void Save();
    }
}