using System;
using System.Diagnostics.Metrics;
using System.Threading;

namespace Synchronize
{
    class Counter
    {
        const int LOOP_COUNT = 100;

        readonly object thisLock;

        private int count;
        public int Count
        {
            get { return count; }
        }

        public Counter()
        {
            thisLock = new object();
            count = 0;
        }

        /*
        public void Increase()
        {
            int loopCount = LOOP_COUNT;
            while (loopCount-- > 0)
            {
                lock (thisLock)
                {
                    Console.WriteLine("Inc Running");
                    count = count + 1;
                    Console.WriteLine($"{count}");
                }
                Thread.Sleep(1);
            }
        }
        */
        public void Increase()
        {
            int loopCount = LOOP_COUNT;
            while (loopCount-- > 0)
            {
                Console.WriteLine("Inc Running");
                count = count + 1;
                Console.WriteLine($"{count}");

                Thread.Sleep(1);
            }
        }
        /*
        public void Decrease()
        {
            int loopCount = LOOP_COUNT;
            while (loopCount-- > 0)
            {
                lock (thisLock)
                {
                    Console.WriteLine("Dec Running");
                    count = count - 1;
                    Console.WriteLine($"{count}");
                }
                Thread.Sleep(1);
            }
        }
        */
        public void Decrease()
        {
            int loopCount = LOOP_COUNT;
            while (loopCount-- > 0)
            {
                Console.WriteLine("Dec Running");
                count = count - 1;
                Console.WriteLine($"{count}");

                Thread.Sleep(1);
            }
        }
    }
    
    class MainApp
    {
        static void Main(string[] args)
        {
            Counter counter = new Counter();

            Thread incThread = new Thread(new ThreadStart(counter.Increase));
            Thread decThread = new Thread(new ThreadStart(counter.Decrease));

            incThread.Start();
            decThread.Start();

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("...");
            }

            incThread.Join(); // incThread가 종료될때까지 Main스레드가 종료됩니다.          

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("...");
            }

            Console.WriteLine(counter.Count);              
        }
    }
}
