using System;
using System.Collections;

namespace IngameScript
{
    public class SampleTask : ITask
    {
        private static long _nextId = 0;
        public long Id { get; }
        public string Name => "Sample Task";
        public TaskPriority Priority => TaskPriority.Normal;
        public TaskType Type => TaskType.Repeating;
        public TaskStatus Status { get; private set; }
        public Exception Exception { get; private set; }

        private readonly IServiceProviderV2 _provider;
        private int _count = 0;
        private bool _isStopped = false;

        public event Action<ITask> Done;

        public SampleTask(IServiceProviderV2 provider)
        {
            Id = ++_nextId;
            Status = TaskStatus.Pending;
            _provider = provider;
        }

        public IEnumerator Run()
        {
            Status = TaskStatus.Running;
            while (!_isStopped)
            {
                yield return TaskSchedulerExtensions.Wait(300);
                var log = _provider.GetService<ILogProvider>();
                log.Info($"Scheduled task running. Count: {++_count}");
                log.Debug("This is a debug message from the scheduled task.");
            }
            // Status is set by Stop() or when the task completes naturally.
            // If the loop finishes without being stopped, it's completed.
            if (!_isStopped)
            {
                Status = TaskStatus.Completed;
            }
            Done?.Invoke(this);
        }

        public void Stop()
        {
            _isStopped = true;
            Status = TaskStatus.Stopped;
        }

        public void Reset()
        {
            _isStopped = false;
            _count = 0;
            Status = TaskStatus.Pending;
            Exception = null;
        }

        public void SetFaulted(Exception ex)
        {
            Status = TaskStatus.Faulted;
            Exception = ex;
            Done?.Invoke(this);
        }

        public void SetCompleted()
        {
            Status = TaskStatus.Completed;
            Done?.Invoke(this);
        }
    }
}