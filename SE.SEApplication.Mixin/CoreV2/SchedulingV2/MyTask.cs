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
        {
            // For non-repeating tasks, the factory will just return the same instance.
        }


        public IEnumerator Run()
        {
            Status = TaskStatus.Running;
            while (_coroutine.MoveNext())
            {
                yield return _coroutine.Current;
            }
            Status = TaskStatus.Completed;
            Done?.Invoke(this);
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
    }
}
