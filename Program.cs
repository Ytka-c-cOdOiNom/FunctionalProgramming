using System;
using System.Collections.Generic;

namespace LazyEvaluationComplete
{
    public delegate R MyMapper<T, R>(T item);
    public delegate bool MyPredicate<T>(T item);
    public delegate TAcc MyReducer<T, TAcc>(TAcc acc, T item);
    public delegate IEnumerable<T> LazyPipelineStep<T>(IEnumerable<T> source);
    public delegate IEnumerable<object> LazyEngineStep(IEnumerable<object> source);
    public static class LazyEngine
    {
        public static IEnumerable<T> LazyFilter<T>(IEnumerable<T> source, MyPredicate<T> predicate)
        {
            foreach (var item in source)
            {
                if (predicate(item)) yield return item;
            }
        }
        public static IEnumerable<R> LazyMap<T, R>(IEnumerable<T> source, MyMapper<T, R> mapper)
        {
            foreach (var item in source)
            {
                yield return mapper(item);
            }
        }
        public static IEnumerable<long> LazySquare(IEnumerable<long> source)
        {
            return LazyMap(source, x => x * x);
        }
        public static IEnumerable<T> Pipeline<T>(IEnumerable<T> data, params LazyPipelineStep<T>[] steps)
        {
            var currentStream = data;
            foreach (var step in steps)
            {
                currentStream = step(currentStream);
            }
            return currentStream;
        }
        public static IEnumerable<T> Debug<T>(IEnumerable<T> source, string stepName = "Debug")
        {
            foreach (var item in source)
            {
                Console.WriteLine($"   [{stepName}] Processing {item}");
                yield return item;
            }
        }
        public static MyMapper<T, V> Compose<T, U, V>(MyMapper<U, V> f, MyMapper<T, U> g)
        {
            return x => f(g(x));
        }
        public static TAcc Reduce<T, TAcc>(IEnumerable<T> source, TAcc seed, MyReducer<T, TAcc> reducer)
        {
            TAcc acc = seed;
            foreach (var item in source) acc = reducer(acc, item);
            return acc;
        }
        public static IEnumerable<T> Take<T>(IEnumerable<T> source, int count)
        {
            int i = 0;
            foreach (var item in source)
            {
                if (i >= count) yield break;
                yield return item;
                i++;
            }
        }
    }

    class Program
    {
        #region Завдання 1: Порівняння Eager vs Lazy
        static List<long> EagerSquares(List<long> data)
        {
            var res = new List<long>();
            foreach (var x in data) res.Add(x * x);
            return res;
        }
        #endregion

        #region Завдання 2, 12, 15: Генератори (yield)
        static IEnumerable<long> GenerateNumbers(long n)
        {
            for (long i = 1; i <= n; i++) yield return i;
        }

        static IEnumerable<long> InfiniteNumbers()
        {
            long i = 1;
            while (true) yield return i++;
        }

        static IEnumerable<string> ReadLinesSimulated()
        {
            yield return "Line 1: Log started";
            yield return "Line 2: Data loaded";
            yield return "Line 3: Error 404";
            yield return "Line 4: Process finished";
        }
        #endregion

        static void Main()
        {
            Console.WriteLine("========== Завдання 1: Порівняння Eager vs Lazy ==========");
            var baseData = new List<long> { 1, 2, 3, 4, 5 };
            var eagerResult = EagerSquares(baseData);
            var lazyResult = LazyEngine.LazySquare(baseData);
            
            Console.WriteLine($"Тип Eager: {eagerResult.GetType().Name}");
            Console.WriteLine($"Тип Lazy: {lazyResult.GetType().Name}"); 
            Console.WriteLine();

            Console.WriteLine("========== Завдання 2 & 3: Генератор з yield та Lazy квадрат ==========");
            var gen = GenerateNumbers(5);
            var lazySq = LazyEngine.LazySquare(gen);
            Console.WriteLine($"Генератор квадратів: {string.Join(", ", lazySq)}\n");

            Console.WriteLine("========== Завдання 4: Lazy filter ==========");
            var filtered = LazyEngine.LazyFilter(GenerateNumbers(10), x => x > 5);
            Console.WriteLine($"Числа > 5: {string.Join(", ", filtered)}\n");

            Console.WriteLine("========== Завдання 5: Lazy map ==========");
            var mapped = LazyEngine.LazyMap(GenerateNumbers(3), x => x * 10);
            Console.WriteLine($"Помножено на 10: {string.Join(", ", mapped)}\n");

            Console.WriteLine("========== Завдання 6: Комбінування ==========");
            var data10 = GenerateNumbers(10);
            var evens = LazyEngine.LazyFilter(data10, x => x % 2 == 0);
            var sqEvens = LazyEngine.LazyMap(evens, x => x * x);
            Console.WriteLine($"Парні -> Квадрати: {string.Join(", ", sqEvens)}\n");

            Console.WriteLine("========== Завдання 7 & 8: Lazy Pipeline ==========");
            var hugeData = GenerateNumbers(1_000_000); 
            var pipelineResult = LazyEngine.Pipeline(
                hugeData,
                stream => LazyEngine.LazyFilter(stream, x => x % 2 == 0),
                stream => LazyEngine.LazyMap(stream, x => x * x)
            );
            var first5Pipeline = LazyEngine.Take(pipelineResult, 5);
            Console.WriteLine($"Перші 5 квадратів парних чисел з 1 млн: {string.Join(", ", first5Pipeline)}\n");

            Console.WriteLine("========== Завдання 9 & 14: Відкладене виконання та Логування (Debug) ==========");
            var demoData = GenerateNumbers(3);
            var pipelineWithLog = LazyEngine.Pipeline(
                demoData,
                stream => LazyEngine.Debug(stream, "1. Отримано з джерела"),
                stream => LazyEngine.LazyMap(stream, x => x * 10),
                stream => LazyEngine.Debug(stream, "2. Після множення на 10")
            );
            
            Console.WriteLine("Пайплайн створено. Починаємо обхід (ітерацію):");
            foreach (var item in pipelineWithLog) 
            {
                Console.WriteLine($"-> Знайдено значення: {item}");
            }
            Console.WriteLine();

            Console.WriteLine("========== Завдання 10 & 15: Обчислення on-demand та Нескінченна послідовність ==========");
            var infiniteStream = InfiniteNumbers();
            var infiniteSquares = LazyEngine.LazySquare(infiniteStream);
            
            using (var enumerator = infiniteSquares.GetEnumerator())
            {
                enumerator.MoveNext(); Console.WriteLine($"next(): {enumerator.Current}");
                enumerator.MoveNext(); Console.WriteLine($"next(): {enumerator.Current}");
                enumerator.MoveNext(); Console.WriteLine($"next(): {enumerator.Current}");
            }
            Console.WriteLine();

            Console.WriteLine("========== Завдання 11: Великий діапазон ==========");
            var billionData = GenerateNumbers(1_000_000_000); 
            var first10Billion = LazyEngine.Take(billionData, 10);
            Console.WriteLine($"Перші 10 з мільярда: {string.Join(", ", first10Billion)}\n");

            Console.WriteLine("========== Завдання 12: Читання файлу (імітація) ==========");
            var lines = ReadLinesSimulated();
            var errorLines = LazyEngine.LazyFilter(lines, line => line.Contains("Error"));
            Console.WriteLine($"Знайдено помилки: {string.Join(", ", errorLines)}\n");

            Console.WriteLine("========== Завдання 13: Обробка транзакцій (DE стиль) ==========");
            var txResult = LazyEngine.Pipeline(
                GenerateNumbers(1_000_000),
                stream => LazyEngine.LazyFilter(stream, x => x % 2 == 0),
                stream => LazyEngine.LazyMap(stream, x => x * 10),
                stream => LazyEngine.Take(stream, 100)
            );
            var txSum = LazyEngine.Reduce(txResult, 0L, (acc, x) => acc + x);
            Console.WriteLine($"Сума перших 100 парних транзакцій * 10: {txSum}\n");

            Console.WriteLine("========== Завдання 16: Compose lazy functions ==========");
            MyMapper<long, long> multiplyBy2 = x => x * 2;
            MyMapper<long, long> add10 = x => x + 10;
            var composedAction = LazyEngine.Compose(add10, multiplyBy2); 
            var composedMapped = LazyEngine.LazyMap(GenerateNumbers(5), composedAction);
            Console.WriteLine($"Compose (x * 2) + 10: {string.Join(", ", composedMapped)}\n");

            Console.WriteLine("========== Завдання 17: Lazy reduce ==========");
            var lazySource = LazyEngine.Debug(GenerateNumbers(3), "Reduce Pull");
            var reducedValue = LazyEngine.Reduce(lazySource, 0L, (acc, x) => acc + x);
            Console.WriteLine($"Результат Lazy Reduce: {reducedValue}\n");

            Console.WriteLine("========== Завдання 18: Lazy Data Processing Engine ==========");
            IEnumerable<object> baseStream = LazyEngine.LazyMap(GenerateNumbers(1_000), x => (object)x);

            LazyEngineStep filterOdd = stream => LazyEngine.LazyFilter(stream, x => (long)x % 2 != 0);
            LazyEngineStep mapString = stream => LazyEngine.LazyMap(stream, x => (object)$"Item_{x}");
            LazyEngineStep takeThree = stream => LazyEngine.Take(stream, 3);

            IEnumerable<object> RunEngine(IEnumerable<object> data, params LazyEngineStep[] steps)
            {
                var current = data;
                foreach (var step in steps) current = step(current);
                return current; 
            }

            var engineOutput = RunEngine(baseStream, filterOdd, mapString, takeThree);
            
            Console.WriteLine("Результат роботи Engine (генератори object):");
            foreach (var res in engineOutput) Console.WriteLine(res);

            Console.ReadLine();
        }
    }
}