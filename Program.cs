using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace ConcurrencyFP
{
    public delegate void MyAction();
    public delegate R MyMapDelegate<T, R>(T item);
    public delegate bool MyFilterDelegate<T>(T item);
    public delegate TAcc MyReduceDelegate<T, TAcc>(TAcc acc, T item);
    public delegate List<object> ParallelStepDelegate(List<object> data);
    public abstract class Result<T> { }
    public class Ok<T> : Result<T>
    {
        public T Value { get; }
        public Ok(T val) => Value = val;
        public override string ToString() => $"Ok({Value})";
    }
    public class Error<T> : Result<T>
    {
        public string Message { get; }
        public Error(string msg) => Message = msg;
        public override string ToString() => $"Error({Message})";
    }
    public static class ParallelEngine
    {
        public static List<R> SequentialMap<T, R>(List<T> source, MyMapDelegate<T, R> mapper)
        {
            var res = new List<R>(source.Count);
            foreach (var item in source) res.Add(mapper(item));
            return res;
        }
        public static List<R> ParallelMap<T, R>(List<T> source, MyMapDelegate<T, R> mapper)
        {
            R[] results = new R[source.Count];
            Parallel.For(0, source.Count, i =>
            {
                results[i] = mapper(source[i]);
            });

            var resList = new List<R>(source.Count);
            foreach (var item in results) resList.Add(item);
            return resList;
        }
        public static List<T> ParallelFilter<T>(List<T> source, MyFilterDelegate<T> predicate)
        {
            bool[] flags = new bool[source.Count];
            Parallel.For(0, source.Count, i =>
            {
                flags[i] = predicate(source[i]);
            });

            var resList = new List<T>();
            for (int i = 0; i < source.Count; i++)
            {
                if (flags[i]) resList.Add(source[i]);
            }
            return resList;
        }
        public static TAcc Reduce<T, TAcc>(List<T> source, TAcc seed, MyReduceDelegate<T, TAcc> reducer)
        {
            TAcc acc = seed;
            foreach (var item in source) acc = reducer(acc, item);
            return acc;
        }
        public static List<Result<R>> SafeParallelMap<T, R>(List<T> source, MyMapDelegate<T, R> mapper)
        {
            Result<R>[] results = new Result<R>[source.Count];
            Parallel.For(0, source.Count, i =>
            {
                try
                {
                    results[i] = new Ok<R>(mapper(source[i]));
                }
                catch (Exception ex)
                {
                    results[i] = new Error<R>(ex.Message);
                }
            });

            var resList = new List<Result<R>>(source.Count);
            foreach (var r in results) resList.Add(r);
            return resList;
        }
        public static List<object> RunPipeline(List<object> data, params ParallelStepDelegate[] steps)
        {
            var current = data;
            foreach (var step in steps) current = step(current);
            return current;
        }
    }

    class Program
    {
        static int globalCounter1 = 0;
        static int globalCounter2 = 0;
        static readonly object _lock = new object();

        static void Main()
        {
            Console.WriteLine("========== Завдання 1: Race Condition ==========");
            Thread t1 = new Thread(() => { for (int i = 0; i < 100000; i++) globalCounter1++; });
            Thread t2 = new Thread(() => { for (int i = 0; i < 100000; i++) globalCounter1++; });
            t1.Start(); t2.Start();
            t1.Join(); t2.Join();
            Console.WriteLine($"Очікувалось: 200000. Фактично (без lock): {globalCounter1}\n");

            Console.WriteLine("========== Завдання 2: Усунення проблеми (Lock) ==========");
            Thread t3 = new Thread(() => { for (int i = 0; i < 100000; i++) lock (_lock) globalCounter2++; });
            Thread t4 = new Thread(() => { for (int i = 0; i < 100000; i++) lock (_lock) globalCounter2++; });
            t3.Start(); t4.Start();
            t3.Join(); t4.Join();
            Console.WriteLine($"Очікувалось: 200000. Фактично (з lock): {globalCounter2}\n");

            Console.WriteLine("========== Завдання 3 & 4: Без mutable state та Паралельна обробка ==========");
            MyMapDelegate<int, int> statelessIncrement = x => x + 1;
            var data4 = new List<int> { 1, 2, 3, 4, 5 };
            var incremented = ParallelEngine.ParallelMap(data4, statelessIncrement);
            var squared = ParallelEngine.ParallelMap(incremented, x => x * x);
            Console.WriteLine($"Оригінал: 1,2,3,4,5 -> Інкремент + Квадрат: {string.Join(", ", squared)}\n");

            Console.WriteLine("========== Завдання 6: Порівняння часу ==========");
            var largeData = new List<long>(1_000_000);
            for (long i = 0; i < 1_000_000; i++) largeData.Add(i);

            MyMapDelegate<long, long> heavyMath = x => { long res = x; for (int i = 0; i < 50; i++) res += i; return res; };

            var sw = Stopwatch.StartNew();
            ParallelEngine.SequentialMap(largeData, heavyMath);
            sw.Stop();
            Console.WriteLine($"Послідовний Map (1 млн. елементів): {sw.ElapsedMilliseconds} мс");

            sw.Restart();
            ParallelEngine.ParallelMap(largeData, heavyMath);
            sw.Stop();
            Console.WriteLine($"Паралельний Map (1 млн. елементів): {sw.ElapsedMilliseconds} мс\n");

            Console.WriteLine("========== Завдання 7: CPU-bound задача ==========");
            MyMapDelegate<long, long> heavyTask = x =>
            {
                long total = 0;
                for (int i = 0; i < 1_000_000; i++) total += i * x; 
                return total;
            };
            var smallData = new List<long> { 1, 2, 3, 4 };

            sw.Restart();
            ParallelEngine.SequentialMap(smallData, heavyTask);
            sw.Stop();
            Console.WriteLine($"Sequential Heavy Task: {sw.ElapsedMilliseconds} мс");

            sw.Restart();
            ParallelEngine.ParallelMap(smallData, heavyTask);
            sw.Stop();
            Console.WriteLine($"Parallel Heavy Task (ThreadPool/Task): {sw.ElapsedMilliseconds} мс\n");

            Console.WriteLine("========== Завдання 8 & 11: Паралельний pipeline та транзакції ==========");
            var transactions = new List<long>(1_000_000);
            for (long i = 0; i < 1_000_000; i++) transactions.Add(i);

            sw.Restart();
            var filteredTx = ParallelEngine.ParallelFilter(transactions, x => x % 2 == 0); 
            var mappedTx = ParallelEngine.ParallelMap(filteredTx, x => x * 10);            
            var sumTx = ParallelEngine.Reduce(mappedTx, 0L, (acc, x) => acc + x);          
            sw.Stop();
            Console.WriteLine($"Pipeline транзакцій (1 млн) виконано за {sw.ElapsedMilliseconds} мс. Сума: {sumTx}\n");

            Console.WriteLine("========== Завдання 9: Functional Pipeline API ==========");
            var objData = new List<object> { 1L, 2L, 3L, 4L, 5L };

            ParallelStepDelegate stepMap = stream =>
            {
                var typed = new List<long>();
                foreach (var o in stream) typed.Add((long)o);
                var mapped = ParallelEngine.ParallelMap(typed, x => x * x);
                var res = new List<object>();
                foreach (var m in mapped) res.Add(m);
                return res;
            };

            var pipedResult = ParallelEngine.RunPipeline(objData, stepMap);
            Console.WriteLine($"Pipeline об'єктів (Квадрати): {string.Join(", ", pipedResult)}\n");

            Console.WriteLine("========== Завдання 10: Safe execution ==========");
            MyMapDelegate<int, int> riskyFunc = x =>
            {
                if (x == 0) throw new DivideByZeroException("Cannot divide by zero");
                return 100 / x;
            };
            var riskyData = new List<int> { 10, 5, 0, 2 };
            var safeResults = ParallelEngine.SafeParallelMap(riskyData, riskyFunc);

            Console.WriteLine("Безпечна обробка:");
            foreach (var r in safeResults) Console.WriteLine($" - {r}");
            Console.WriteLine();

            Console.WriteLine("========== Завдання 12: API Simulation ==========");
            MyMapDelegate<int, int> fetchApiSim = x =>
            {
                Thread.Sleep(500); 
                return x * 10;
            };

            var apiIds = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            sw.Restart();
            ParallelEngine.SequentialMap(apiIds, fetchApiSim);
            sw.Stop();
            Console.WriteLine($"Послідовний Fetch (10 елементів по 0.5с): {sw.ElapsedMilliseconds} мс");

            sw.Restart();
            var parallelFetchRes = ParallelEngine.ParallelMap(apiIds, fetchApiSim);
            sw.Stop();
            Console.WriteLine($"Паралельний Fetch (10 елементів по 0.5с одночасно): {sw.ElapsedMilliseconds} мс");
            Console.WriteLine($"Результат API: {string.Join(", ", parallelFetchRes)}");

            Console.ReadLine();
        }
    }
}