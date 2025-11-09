using Sandbox.ModAPI.Ingame;
using System;
using System.Collections.Generic;
using System.Text;

namespace IngameScript
{     
    public interface IMyApp
    {
        IMyAppProvider MyApp { get; }

        IServiceProvider Services { get; }

        void Run(string argument, UpdateType updateSource);

        void Save();
    }
}
