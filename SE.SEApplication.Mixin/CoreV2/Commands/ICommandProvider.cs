using System;
using System.Collections.Generic;

namespace IngameScript
{
    public partial interface IMyAppProvider
    {
        ICommandProvider Command { get; }
    }

    public interface ICommandProvider
    {
        void AddCommand(ICommand command);
        void AddCommand(string name, string description, Action<List<string>> action);
        bool Execute(string commandString);
        void RemoveCommand(string name);
    }
}