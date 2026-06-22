namespace Server
{
    public static class Class
    {
        private static int count;
        private static readonly ReaderWriterLockSlim _lock = new ReaderWriterLockSlim();
        public static int GetCount()
        {
            _lock.EnterReadLock();
            try 
            {
                return count;
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }

        public static void AddToCount(int newCount)
        {
            _lock.EnterWriteLock();
            try
            {
                count = newCount;
            }
            finally
            {
                _lock.ExitWriteLock();
            }
        }
    }
}
