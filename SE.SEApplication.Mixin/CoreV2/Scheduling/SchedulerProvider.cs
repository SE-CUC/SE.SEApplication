using System.Collections;
using System.Collections.Generic;

namespace IngameScript
{
    public class SchedulerProvider : ISchedulerProvider
    {
        private readonly List<IEnumerator> _tasks = new List<IEnumerator>();
        private readonly ILogProvider _logProvider;

        public SchedulerProvider(ILogProvider logProvider)
        {
            _logProvider = logProvider;
        }

        public void AddTask(IEnumerator task)
        {
            if (task != null)
            {
                _tasks.Add(task);
                _logProvider?.Debug($"Task added to scheduler. Total tasks: {_tasks.Count}");
            }
            else
            {
                _logProvider?.Debug("Attempted to add a null task to scheduler.");
            }
        }

        public void RemoveTask(IEnumerator task)
        {
            if (task != null)
            {
                if (_tasks.Remove(task))
                {
                    _logProvider?.Debug($"Task removed from scheduler. Total tasks: {_tasks.Count}");
                }
                else
                {
                    _logProvider?.Debug("Attempted to remove a non-existent task from scheduler.");
                }
            }
            else
            {
                _logProvider?.Debug("Attempted to remove a null task from scheduler.");
            }
        }

        public void Tick()
        {
            if (_tasks.Count == 0)
            {
                return;
            }

            _logProvider?.Debug($"Processing {_tasks.Count} scheduled tasks.");

            // Iterate backwards because we might remove items
            for (int i = _tasks.Count - 1; i >= 0; i--)
            {
                var task = _tasks[i];
                try
                {
                    if (!task.MoveNext())
                    {
                        // Task is finished, remove it
                        _tasks.RemoveAt(i);
                        _logProvider?.Debug($"Task finished and removed. Remaining tasks: {_tasks.Count}");
                    }
                }
                catch (System.Exception ex)
                {
                    _logProvider?.Error(ex, $"Error during task execution. Task will be removed.");
                    _tasks.RemoveAt(i); // Remove faulty task
                }
            }
        }
    }
}

