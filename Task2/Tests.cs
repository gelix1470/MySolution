using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    public static class Tests
    {
        public static void ParallelReaders()
        {
            Console.WriteLine("Параллельное чтение");
            Server.AddToCount(100); 

            var startSignal = new ManualResetEventSlim(false);
            var readersFinished = 0;
            const int readerCount = 5;

            for (int i = 0; i < readerCount; i++)
            {
                int readerId = i;
                Task.Run(() =>
                {
                    startSignal.Wait();
                    Console.WriteLine($"  Читатель {readerId} начинает чтение...");
                    var value = Server.GetCount();
                    Console.WriteLine($"  Читатель {readerId} прочитал: {value}");
                    Interlocked.Increment(ref readersFinished);
                });
            }

            Console.WriteLine(" Запускаем всех читателей одновременно");


            startSignal.Set();
            while (readersFinished < readerCount)
            {
                Thread.Sleep(10);
            }

            Console.WriteLine("Все читатели завершили чтение параллельно");
        }
        
        public static void ExclusiveWriters()
        {
            Console.WriteLine("Эксклюзивная запись");
            Server.AddToCount(-Server.GetCount());

            var writersRunning = 0;
            var maxConcurrentWriters = 0;
            var writersFinished = 0;
            var lockObj = new object();
            var random = new Random();

            for (int i = 0; i < 3; i++)
            {
                int writerId = i;
                Task.Run(() =>
                {
                   
                    lock (lockObj)
                    {
                        writersRunning++;//Считаем писателей
                        if (writersRunning > maxConcurrentWriters)
                            maxConcurrentWriters = writersRunning;
                    }
                    int newValue = Server.AddToCount(10);
                    lock (lockObj)
                    {
                        Console.WriteLine($"  Писатель {writerId}: записал, новое значение: {newValue}");
                        writersRunning--;
                    }
                    Interlocked.Increment(ref writersFinished);
                });
            }

            while (writersFinished < 3)//Ожидание завершения
                Thread.Sleep(10);

            Console.WriteLine($"Максимум писателей одновременно: {maxConcurrentWriters}");
            Console.WriteLine($"Итоговое значение: {Server.GetCount()} (ожидалось: 30)");
        }

        public static void ReadersWaitForWriters()
        {
            Server.AddToCount(-Server.GetCount()); 
            Server.AddToCount(50); 

            int readerResult = 0;
            var writerStarted = new ManualResetEventSlim(false);
            var writerFinished = new ManualResetEventSlim(false);

            var writerThread = new Thread(() =>
            {
                Thread.Sleep(100); 
                Console.WriteLine("Писатель начинает запись");
                writerStarted.Set();
                int newValue = Server.AddToCount(100);
                Console.WriteLine($"Новое значение после записи {newValue}");
                Thread.Sleep(500); 
                Console.WriteLine("Писатель завершает запись");
                writerFinished.Set();
            });
            var readerThread = new Thread(() =>
            {
                Console.WriteLine("Читатель ожидает писателя");
                writerStarted.Wait();
                Console.WriteLine("Читатель пытается читать во время записи");
                readerResult = Server.GetCount();
                Console.WriteLine($"Читатель прочитал {readerResult} ");
            });

            writerThread.Start();
            readerThread.Start();
            writerThread.Join();
            readerThread.Join();

            Console.WriteLine($"Финальное значение счетчика: {Server.GetCount()}");
            Console.WriteLine($"Читатель получил значение: {readerResult}");
        }

      

    }
}
