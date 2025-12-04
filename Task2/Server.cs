using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    public static class Server
    {
        private static int _count = 0;
        private static readonly ReaderWriterLockSlim _lock = new();

        public static int GetCount()
        {
            try
            {
                _lock.EnterReadLock();
                return _count;
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }

        public static int AddToCount(int value)
        {
            if (value == 0)
                return GetCount(); // Не блокируем если добавляют 0

            try
            {
                _lock.EnterWriteLock(); // Блокируем остальных читателей и писателей
                long newValue = (long)_count + value;
                if (newValue > int.MaxValue || newValue < int.MinValue)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(value),
                        $"Добавление {value} приведет к переполнению счетчика. Текущее значение: {_count}");
                }

                _count += value;
                return _count;
            }
            finally
            {
                _lock.ExitWriteLock();
            }
        }
    }
}
