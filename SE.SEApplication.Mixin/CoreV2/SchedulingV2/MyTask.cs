using System;
using System.Collections;

namespace IngameScript
{
    public class MyTask : ITask
    {
        public long Id { get; }
        public string Name { get; }
        public TaskPriority Priority { get; }
        public TaskType Type { get; }
        public TaskStatus Status { get; private set; }
        public Exception Exception { get; private set; }
        public event Action<ITask> Done;
        private IEnumerator _coroutine;
        private readonly Func<IEnumerator> _coroutineFactory;
        private readonly IIdGenerator _idGenerator = new IdGenerator();

        public MyTask(string name, Func<IEnumerator> coroutineFactory, TaskPriority priority = TaskPriority.Normal, TaskType type = TaskType.Sequential)
        {
            Id = _idGenerator.GetNextId();
            Name = name;
            Priority = priority;
            Type = type;
            Status = TaskStatus.Pending;
            _coroutineFactory = coroutineFactory;
            _coroutine = _coroutineFactory();
        }

        public MyTask(string name, IEnumerator coroutine, TaskPriority priority = TaskPriority.Normal, TaskType type = TaskType.Sequential)
            : this(name, () => coroutine, priority, type)
        { }


        public IEnumerator Run()
        {
            Status = TaskStatus.Running;

            // This is the key change: we yield the result of the inner coroutine's MoveNext.
            // This prevents the stack overflow by not creating a deep call chain within one tick.
            yield return _coroutine;
        }

        public void Stop()
        {
            if (Status == TaskStatus.Running || Status == TaskStatus.Pending)
            {
                Status = TaskStatus.Stopped;
                Done?.Invoke(this);
            }
        }

        public void Reset()
        {
            if (Type == TaskType.Repeating)
            {
                Status = TaskStatus.Pending;
                Exception = null;
                _coroutine = _coroutineFactory();
            }
        }

        public void SetFaulted(Exception ex)
        {
            Status = TaskStatus.Faulted;
            Exception = ex;
        }

        public void SetCompleted()
        {
            Status = TaskStatus.Completed;
            Done?.Invoke(this);
        }
    }
}
