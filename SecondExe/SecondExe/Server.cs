using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondExe
{
    public class Server
    {
        private static int count;
        private static ReaderWriterLockSlim lockSlim = new ReaderWriterLockSlim();

        public static int GetCount()
        {
            lockSlim.EnterReadLock(); // Получаем блокировку для чтения
            try
            {
                return count; // Возвращаем текущее значение count
            }
            finally
            {
                lockSlim.ExitReadLock(); // Освобождаем блокировку для чтения
            }
        }

        public static void AddToCount(int value)
        {
            lockSlim.EnterWriteLock(); // Получаем блокировку для записи
            try
            {
                count += value; // Добавляем значение к count
            }
            finally
            {
                lockSlim.ExitWriteLock(); // Освобождаем блокировку для записи
            }
        }
    }
}
