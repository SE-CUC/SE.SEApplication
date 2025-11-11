namespace IngameScript
{
    public interface IIdGenerator
    {
        long GetNextId();
        long GetCurrentId();
    }
}