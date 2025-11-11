using System;
using System.Collections;

namespace IngameScript
{
    public interface ITask
    {
        long Id { get; }
        string Name { get; }
        TaskPriority Priority { get; }
        TaskType Type { get; }
        TaskStatus Status { get; }
        Exception Exception { get; }
        event Action<ITask> Done;
        IEnumerator Run();
        void Stop();
        void Reset();
        void SetFaulted(Exception ex);
        void SetCompleted();
    }
}
