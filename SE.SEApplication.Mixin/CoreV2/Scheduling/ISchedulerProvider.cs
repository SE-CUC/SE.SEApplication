namespace IngameScript
{
    public partial interface IMyAppProvider
    {
        ISchedulerProvider Scheduler { get; }
    }
}
