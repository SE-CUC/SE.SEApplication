using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using Sandbox.Game.EntityComponents;
using Sandbox.ModAPI.Ingame;
using Sandbox.ModAPI.Interfaces;
using SpaceEngineers.Game.ModAPI.Ingame;
using VRage;
using VRage.Collections;
using VRage.Game;
using VRage.Game.Components;
using VRage.Game.GUI.TextPanel;
using VRage.Game.ModAPI.Ingame;
using VRage.Game.ModAPI.Ingame.Utilities;
using VRage.Game.ObjectBuilders.Definitions;
using VRageMath;

namespace IngameScript
{
    public partial class Program : MyGridProgram
    {
        private ISEApplication _app;

        public Program()
        {
            var builder = SEApplication.CreateBuilder(this);

            builder.Services.AddSingleton(GridTerminalSystem);

            builder.Services.AddSingleton<IMyGridBlocks, MyGridBlocks>(s => new MyGridBlocks(s.GetService<IMyGridTerminalSystem>(), Me.CubeGrid));

            builder.OnMain((str, updt, provider) => Echo($"Main called with argument: {str}, UpdateType: {updt}"));

            builder.OnSave(provider => Echo("Save called"));

            builder.OnMainStart((str, updt, provider) => Echo($"MainStart called with argument: {str}, UpdateType: {updt}"));

            builder.OnMainEnd((str, updt, provider) => Echo($"MainEnd called with argument: {str}, UpdateType: {updt}"));

            _app = builder.Build();
        }

        public void Save() => _app.Save();

        public void Main(string argument, UpdateType updateSource) => _app.Run(argument, updateSource);
    }

    interface IMyGridBlocks
    {
        IMyTerminalBlock[] MyTerminalBlocks { get; }

        string GetBlocksAsString();
    }

    class MyGridBlocks : IMyGridBlocks
    {
        private readonly IMyGridTerminalSystem _gridTerminalSystem;

        private IMyCubeGrid _cubeGrid;
        public MyGridBlocks(IMyGridTerminalSystem gridTerminalSystem, IMyCubeGrid cubeGrid)
        {
            _gridTerminalSystem = gridTerminalSystem;
            _cubeGrid = cubeGrid;
        }

        IMyTerminalBlock[] GetMyBlocks()
        {
            var list = new List<IMyTerminalBlock>();
            _gridTerminalSystem.GetBlocks(list);
            return list.Where(block => block.CubeGrid == _cubeGrid).ToArray();
        }

        public IMyTerminalBlock[] MyTerminalBlocks => GetMyBlocks();
        public string GetBlocksAsString()
        {
            return string.Join(", ", GetMyBlocks().Select(block => block.CustomName));
        }
    }
}
