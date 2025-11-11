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
                yield return TaskSchedulerExtensions.Wait(300); // 5 seconds
                var log = _provider.GetService<ILogProvider>();
                log.Info($"Scheduled task running. Count: {++_count}");
                log.Debug("This is a debug message from the scheduled task.");
            }
            Status = TaskStatus.Stopped;
            Done?.Invoke(this);
        }

        public void Stop()
        {
            _isStopped = true;
        }

        public void Reset()
        {
            
        }

        public void SetFaulted(Exception ex)
        {
            Status = TaskStatus.Faulted;
        }
    }
}