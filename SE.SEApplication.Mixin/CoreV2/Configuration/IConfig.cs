namespace IngameScript
{
    public interface IConfig<T> where T : new()
    {
        T Value { get; }
    }
}