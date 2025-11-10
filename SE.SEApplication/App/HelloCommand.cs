using System;
using System.Collections.Generic;
using System.Linq;

namespace IngameScript
{
    public class HelloCommand : ICommand
    {
        private readonly ILogProvider _log;

        public string Name => "hello";
        public string Description => "Says hello to the argument.";
        public Action<List<string>> Action { get; }

        public HelloCommand(ILogProvider log)
        {
            _log = log;
            Action = (args) =>
            {
                _log.Info($"Hello, {args.FirstOrDefault() ?? "World"}!");
            };
        }
    }
}