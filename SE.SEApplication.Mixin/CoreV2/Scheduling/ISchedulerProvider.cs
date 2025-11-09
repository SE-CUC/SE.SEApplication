using System.Collections;

namespace IngameScript
{
    public partial interface IMyAppProvider
    {
        ISchedulerProvider Scheduler { get; }
    }

    public interface ISchedulerProvider
    {
        // Add a new task to the scheduler
        void AddTask(IEnumerator task);

        // Remove a task from the scheduler
        void RemoveTask(IEnumerator task);
    }
}