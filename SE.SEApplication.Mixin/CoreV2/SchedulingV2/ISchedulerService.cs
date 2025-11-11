using System.Collections;
using System.Collections.Generic;

namespace IngameScript
{
    public interface ISchedulerService
    {
        long AddTask(ITask task);
        long AddTask(string name, IEnumerator coroutine, TaskPriority priority = TaskPriority.Normal, TaskType type = TaskType.Sequential);
        bool RemoveTask(long taskId);
        bool IsTaskRunning(long taskId);
        ITask GetTask(long taskId);
        void Run();
        void Clear();
        int TaskCount { get; }
    }
}
