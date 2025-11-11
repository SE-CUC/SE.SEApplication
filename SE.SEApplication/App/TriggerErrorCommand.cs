using System;
using System.Linq;

namespace IngameScript
{
    public class TriggerErrorCommand : ICommand
    {
        public string Name => "trigger-error";
        public string Description => "Triggers a sample error event.";

        private readonly IEventProvider _eventProvider;

        public TriggerErrorCommand(IEventProvider eventProvider)
        {
            _eventProvider = eventProvider;
        }

        public Action<System.Collections.Generic.List<string>> Action => (args) =>
        {
            _eventProvider.TriggerError(new Exception("This is a simulated error triggered by command."));
        };
    }
}