using System;
using System.Collections;
using System.Collections.Generic;

namespace IngameScript
{
    public class SchedulerService : ISchedulerService
    {
        private readonly ILogProvider _log;

        private readonly LinkedList<ITask> _sequentialTasks = new LinkedList<ITask>();
        private readonly Dictionary<long, ITask> _parallelTasks = new Dictionary<long, ITask>();
        private readonly Dictionary<long, ITask> _repetitiveTasks = new Dictionary<long, ITask>();

        public int TaskCount => _sequentialTasks.Count + _parallelTasks.Count + _repetitiveTasks.Count;

        public SchedulerService(ILogProvider log)
        {
            _log = log;
        }

        public long AddTask(ITask task)
        {
            _log.Debug($"Adding task: {task.Name} (ID: {task.Id})");

            if (GetTask(task.Id) != null)
            {
                _log.Error($"Failed to add task. Task with ID {task.Id} already exists.");
                return -1; 
            }

            if (task.Priority == TaskPriority.Immediate)
            {
                _log.Info($"Executing immediate task ID: {task.Id}...");
                ExecuteImmediate(task);
                _log.Info($"Immediate task ID: {task.Id} finished with status: {task.Status}.");
                return task.Id;
            }

            switch (task.Type)
            {
                case TaskType.Sequential:
                    if (task.Priority == TaskPriority.High)
                        _sequentialTasks.AddFirst(task);
                    else
                        _sequentialTasks.AddLast(task);
                    break;
                case TaskType.Parallel:
                    _parallelTasks[task.Id] = task;
                    break;
                case TaskType.Repeating:
                    _repetitiveTasks[task.Id] = task;
                    break;
            }
            _log.Debug($"Task ID: {task.Id} ({task.Type}) added. Status: {task.Status}.");
            return task.Id;
        }

        public long AddTask(string name, IEnumerator coroutine, TaskPriority priority = TaskPriority.Normal, TaskType type = TaskType.Sequential)
        {
            return AddTask(new MyTask(name, coroutine, priority, type));
        }

        public bool RemoveTask(long taskId)
        {
            ITask taskToRemove = GetTask(taskId);
            if (taskToRemove == null)
            {
                _log.Error($"Failed to remove task. ID not found: {taskId}.");
                return false;
            }

            taskToRemove.Stop(); 

            if (_sequentialTasks.Remove(taskToRemove))
            {
                _log.Info($"Sequential task ID: {taskId} removed.");
                return true;
            }
            if (_parallelTasks.Remove(taskId))
            {
                _log.Info($"Parallel task ID: {taskId} removed.");
                return true;
            }
            if (_repetitiveTasks.Remove(taskId))
            {
                _log.Info($"Repetitive task ID: {taskId} removed.");
                return true;
            }

            return false;
        }

        public bool IsTaskRunning(long taskId)
        {
            ITask task = GetTask(taskId);
            return task != null && (task.Status == TaskStatus.Running || task.Status == TaskStatus.Pending);
        }

        public ITask GetTask(long taskId)
        {
            ITask task;
            if (_parallelTasks.TryGetValue(taskId, out task)) return task;
            if (_repetitiveTasks.TryGetValue(taskId, out task)) return task;
            foreach (var seqTask in _sequentialTasks)
            {
                if (seqTask.Id == taskId)
                    return seqTask;
            }
            return null;
        }

        public void Run()
        {
            RunSequentialTasks();
            RunParallelTasks();
            RunRepetitiveTasks();
        }

        private void ExecuteImmediate(ITask task)
        {
            var enumerator = task.Run();
            while (enumerator.MoveNext()) { }
        }

        private void RunSequentialTasks()
        {
            if (_sequentialTasks.Count == 0)
                return;

            var task = _sequentialTasks.First.Value;
            if (task.Status == TaskStatus.Pending || task.Status == TaskStatus.Running)
            {
                ProcessTask(task);
            }

            if (task.Status == TaskStatus.Completed || task.Status == TaskStatus.Faulted || task.Status == TaskStatus.Stopped)
            {
                _sequentialTasks.RemoveFirst();
                _log.Debug($"Sequential task ID: {task.Id} finished with status: {task.Status}.");
            }
        }

        private void RunParallelTasks()
        {
            if (_parallelTasks.Count == 0)
                return;

            var parallelIdsToRemove = new List<long>();
            foreach (var kvp in _parallelTasks)
            {
                var task = kvp.Value;
                if (task.Status == TaskStatus.Pending || task.Status == TaskStatus.Running)
                {
                    ProcessTask(task);
                }

                if (task.Status == TaskStatus.Completed || task.Status == TaskStatus.Faulted || task.Status == TaskStatus.Stopped)
                {
                    parallelIdsToRemove.Add(task.Id);
                    _log.Debug($"Parallel task ID: {task.Id} finished with status: {task.Status}.");
                }
            }

            foreach (var id in parallelIdsToRemove)
            {
                _parallelTasks.Remove(id);
            }
        }

        private void RunRepetitiveTasks()
        {
            if (_repetitiveTasks.Count == 0)
                return;

            foreach (var kvp in _repetitiveTasks)
            {
                var task = kvp.Value;
                ProcessTask(task);              
            }
        }

        private void ProcessTask(ITask task)
        {
            if (task.Type != TaskType.Repeating && (task.Status == TaskStatus.Stopped || task.Status == TaskStatus.Faulted || task.Status == TaskStatus.Completed))
            {
                return; 
            }

            if (task.Type == TaskType.Repeating)
            {
                if (task.Status == TaskStatus.Stopped)
                {
                    return;
                }
                if (task.Status == TaskStatus.Completed || task.Status == TaskStatus.Faulted)
                {
                    (task as MyTask)?.Reset();
                }
            }

            try
            {
                var enumerator = task.Run();
                if (!enumerator.MoveNext())
                {
                    // If MoveNext is false, the task has completed its work for this cycle or finished entirely.
                    // For non-repeating tasks, this means they are done.
                    if (task.Status != TaskStatus.Faulted && task.Status != TaskStatus.Stopped)
                    {
                        (task as MyTask)?.SetCompleted(); // A new method to finalize the state
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error($"Error processing task ID: {task.Id}, Name: {task.Name}. Exception: {ex.Message}");
                (task as MyTask)?.SetFaulted(ex);
            }
        }


        public void Clear()
        {
            _sequentialTasks.Clear();
            _parallelTasks.Clear();
            _repetitiveTasks.Clear();
        }
    }
}
