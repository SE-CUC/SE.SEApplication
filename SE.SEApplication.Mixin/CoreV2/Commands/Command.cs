using System;
using System.Collections.Generic;

namespace IngameScript
{
    public class Command : ICommand
    {
        public string Name { get; }
        public string Description { get; }
        public Action<List<string>> Action { get; }

        public Command(string name, string description, Action<List<string>> action)
        {
            Name = name;
            Description = description;
            Action = action;
        }
    }
}
