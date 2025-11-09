using System;
using System.Collections.Generic;
using System.Linq;

namespace IngameScript
{
    public class CommandProvider : ICommandProvider
    {
        private readonly Dictionary<string, ICommand> _commands = new Dictionary<string, ICommand>(StringComparer.OrdinalIgnoreCase);
        private readonly ILogProvider _logProvider;

        public CommandProvider(ILogProvider logProvider)
        {
            _logProvider = logProvider;
        }

        public void AddCommand(ICommand command)
        {
            _commands[command.Name] = command;
            _logProvider?.Debug($"Command '{command.Name}' added.");
        }

        public void AddCommand(string name, string description, Action<List<string>> action)
        {
            AddCommand(new Command(name, description, action));
        }

        public void RemoveCommand(string name)
        {
            if (_commands.Remove(name))
            {
                _logProvider?.Debug($"Command '{name}' removed.");
            }
            else
            {
                _logProvider?.Debug($"Attempted to remove non-existent command '{name}'.");
            }
        }

        public bool Execute(string commandString)
        {
            if (string.IsNullOrWhiteSpace(commandString))
            {
                _logProvider?.Debug("Attempted to execute empty command string.");
                return false;
            }

            var parts = commandString.Split(' ').ToList();
            var commandName = parts[0];
            var args = parts.Skip(1).ToList();

            ICommand command;
            if (_commands.TryGetValue(commandName, out command))
            {
                try
                {
                    _logProvider?.Info($"Executing command '{commandName}' with args: {string.Join(", ", args)}");
                    command.Action(args);
                    return true;
                }
                catch (Exception ex)
                {
                    _logProvider?.Error(ex, $"Error executing command '{commandName}'.");
                    return false;
                }
            }
            _logProvider?.Debug($"Attempted to execute unknown command '{commandName}'.");
            return false;
        }

        public IEnumerable<ICommand> GetCommands()
        {
            return _commands.Values;
        }
    }
}
