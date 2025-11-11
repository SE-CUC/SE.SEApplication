namespace IngameScript
{
    public class IdGenerator : IIdGenerator
    {
        private static long _nextId = 0;

        public long GetNextId()
        {
            return _nextId++;
        }

        public long GetCurrentId()
        {
            return _nextId;
        }
    }
}