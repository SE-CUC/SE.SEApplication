namespace IngameScript
{
    public class SchedulerProviderV2 : ISchedulerProviderV2
    {
        private readonly ISchedulerService _schedulerService;

        public SchedulerProviderV2(ISchedulerService schedulerService)
        {
            _schedulerService = schedulerService;
        }

        public ISchedulerService GetScheduler()
        {
            return _schedulerService;
        }
    }
}
