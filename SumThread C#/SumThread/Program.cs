using System;
using System.Threading;

namespace ThreadDemo
{

    class SumThread
    {
        private int id;                    
        private int step;                  
        private volatile bool running;     
        private long sum;                 
        private int count;          
        private Thread thread;     

     
        public SumThread(int id, int step)
        {
            this.id = id;
            this.step = step;
            this.running = true;
            this.sum = 0;
            this.count = 0;

        
            this.thread = new Thread(new ThreadStart(Run));
        }

     
        public void Start()
        {
            thread.Start();
        }

    
        public void Stop()
        {
            running = false;
        }

  
        public void Join()
        {
            thread.Join();
        }


        private void Run()
        {
            int current = 0; 

    
            while (running)
            {
                sum += current;     
                count++;             
                current += step;     

        
                Thread.Sleep(0);
            }

        
            Console.WriteLine($"Thread {id}: Sum = {sum}, Count = {count}");
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
           
            int numThreads = 8;        // Кількість потоків (2, 4, 8)
            int step = 1;              
            int workTimeSeconds = 30;   // Час роботи в секундах
                                      

            // Масив для зберігання всіх потоків
            SumThread[] threads = new SumThread[numThreads];

        
            Console.WriteLine("=== C# MULTITHREADING PROGRAM ===");
            Console.WriteLine($"Number of threads: {numThreads}");
            Console.WriteLine($"Sequence step: {step}");
            Console.WriteLine($"Work time: {workTimeSeconds} sec\n");

     
            for (int i = 0; i < numThreads; i++)
            {
                threads[i] = new SumThread(i, step);
                threads[i].Start();
                Console.WriteLine($"Thread {i} started");
            }

  
            Console.WriteLine($"\nMain thread waiting {workTimeSeconds} seconds...");
            Thread.Sleep(workTimeSeconds * 1000);

        
            Console.WriteLine("\nStopping threads...");
            for (int i = 0; i < numThreads; i++)
            {
                threads[i].Stop();
            }

        
            Console.WriteLine("Waiting for threads to finish...");
            for (int i = 0; i < numThreads; i++)
            {
                threads[i].Join();
            }


            Console.WriteLine("\nALL THREADS FINISHED!");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}