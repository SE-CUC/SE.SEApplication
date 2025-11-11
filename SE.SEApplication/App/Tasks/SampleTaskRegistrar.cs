using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace IngameScript
{
    public class SampleTaskRegistrar
    {
        public static void RegisterSampleTasks(IMyAppBuilder builder)
        {
            builder.OnBuild(provider =>
            {
                var log = provider.GetService<ILogProvider>();
                var scheduler = provider.GetService<ISchedulerService>();

                // Add a high priority sequential task
                scheduler.AddTask("High Priority Sequential Task", HighPrioritySequentialTaskYsync(log), TaskPriority.High, TaskType.Sequential);

                // Add a normal priority sequential task
                scheduler.AddTask("Normal Priority Sequential Task", NormalPrioritySequentialTaskYsync(log), TaskPriority.Normal, TaskType.Sequential);

                // Add a parallel task
                scheduler.AddTask("Parallel Task 1", ParallelTask(log, "Task 1"), TaskPriority.Normal, TaskType.Parallel);
                scheduler.AddTask("Parallel Task 2", ParallelTask(log, "Task 2"), TaskPriority.Normal, TaskType.Parallel);

                // Add a repetitive task
                scheduler.AddTask("Repetitive Task", RepetitiveTask(log), TaskPriority.Normal, TaskType.Repeating);

                // Add an immediate task
                scheduler.AddTask("Immediate Task", ImmediateTask(log), TaskPriority.Immediate, TaskType.Sequential);

                log.Info("Added various sample scheduled tasks.");
            });
        }

        private static IEnumerator HighPrioritySequentialTaskYsync(ILogProvider log)
        {
            log.Info("High Priority Sequential Task: Started");
            yield return TaskSchedulerExtensions.Wait(10);
            log.Info("High Priority Sequential Task: Step 1");
            yield return TaskSchedulerExtensions.Wait(10);
            log.Info("High Priority Sequential Task: Finished");
        }

        private static IEnumerator NormalPrioritySequentialTaskYsync(ILogProvider log)
        {
            log.Info("Normal Priority Sequential Task: Started");
            yield return TaskSchedulerExtensions.Wait(5);
            log.Info("Normal Priority Sequential Task: Step 1");
            yield return TaskSchedulerExtensions.Wait(5);
            log.Info("Normal Priority Sequential Task: Finished");
        }

        private static IEnumerator ParallelTask(ILogProvider log, string name)
        {
            log.Info($"Parallel Task {name}: Started");
            yield return TaskSchedulerExtensions.Wait(3);
            log.Info($"Parallel Task {name}: Step 1");
            yield return TaskSchedulerExtensions.Wait(3);
            log.Info($"Parallel Task {name}: Finished");
        }

        private static IEnumerator RepetitiveTask(ILogProvider log)
        {
            log.Info("Repetitive Task: Running...");
            yield return TaskSchedulerExtensions.Wait(1);
        }

        private static IEnumerator ImmediateTask(ILogProvider log)
        {
            log.Info("Immediate Task: Executing immediately!");
            yield return null;
            log.Info("Immediate Task: Finished immediately!");
        }
    }
}