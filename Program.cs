using System;
using System.Collections.Generic;

namespace HigherOrderFunctions
{
    public delegate int UnaryOperation(int x);           
    public delegate int BinaryOperation(int a, int b);   
    public delegate bool PredicateOperation(int x);      
    public delegate List<int> ListOperation(List<int> data); 

    class Program
    {
        #region Завдання 1: Визначення функції вищого порядку
        static int Apply(UnaryOperation func, int x)
        {
            return func(x);
        }
        #endregion

        #region Завдання 2: Передача поведінки
        static int Calculate(BinaryOperation operation, int a, int b)
        {
            return operation(a, b);
        }
        #endregion

        #region Завдання 3: Узагальнення обробки списку
        static List<int> Transform(List<int> data, UnaryOperation func)
        {
            List<int> result = new List<int>();
            foreach (int x in data)
            {
                result.Add(func(x));
            }
            return result;
        }
        #endregion

        #region Завдання 4: Універсальна функція обробки
        static List<int> Process(List<int> data, UnaryOperation transform, PredicateOperation predicate)
        {
            List<int> result = new List<int>();
            foreach (int x in data)
            {
                if (predicate(x))
                {
                    result.Add(transform(x));
                }
            }
            return result;
        }
        #endregion

        #region Завдання 5: Реалізація map
        static List<int> MapCustom(UnaryOperation func, List<int> data)
        {
            List<int> result = new List<int>();
            foreach (int item in data)
            {
                result.Add(func(item));
            }
            return result;
        }
        #endregion

        #region Завдання 6: Реалізація filter
        static List<int> FilterCustom(PredicateOperation func, List<int> data)
        {
            List<int> result = new List<int>();
            foreach (int item in data)
            {
                if (func(item))
                {
                    result.Add(item);
                }
            }
            return result;
        }
        #endregion

        #region Завдання 7: Реалізація reduce
        static int ReduceCustom(BinaryOperation func, List<int> data, int initial)
        {
            int accumulator = initial;
            foreach (int item in data)
            {
                accumulator = func(accumulator, item);
            }
            return accumulator;
        }
        #endregion

        #region Завдання 9: Генератор функцій
        static UnaryOperation Multiplier(int n)
        {
            return x => x * n;
        }
        #endregion

        #region Завдання 10: Closure (Замикання)
        static PredicateOperation MakeFilter(int n)
        {
            return x => x > n;
        }
        #endregion

        #region Завдання 11: Compose
        static UnaryOperation Compose(UnaryOperation f, UnaryOperation g)
        {
            return x => f(g(x));
        }
        #endregion

        #region Завдання 12: Розширена композиція (Compose Many)
        static UnaryOperation ComposeMany(params UnaryOperation[] funcs)
        {
            return x =>
            {
                int result = x;
                for (int i = funcs.Length - 1; i >= 0; i--)
                {
                    result = funcs[i](result);
                }
                return result;
            };
        }
        #endregion

        #region Завдання 13: Pipeline
        static List<int> Pipeline(List<int> data, params ListOperation[] steps)
        {
            List<int> currentData = new List<int>(data);
            foreach (var step in steps)
            {
                currentData = step(currentData);
            }
            return currentData;
        }
        #endregion


        static void Main(string[] args)
        {
            Console.WriteLine("=== Завдання 1: Визначення функції вищого порядку ===");
            Console.WriteLine($"apply(x => x * 2, 5): {Apply(x => x * 2, 5)}");
            Console.WriteLine($"apply(x => x + 10, 5): {Apply(x => x + 10, 5)}\n");

            Console.WriteLine("=== Завдання 2: Передача поведінки ===");
            Console.WriteLine($"Додавання (5, 3): {Calculate((a, b) => a + b, 5, 3)}");
            Console.WriteLine($"Множення (5, 3): {Calculate((a, b) => a * b, 5, 3)}");
            Console.WriteLine($"Піднесення до степеня (2, 3): {Calculate((a, b) => (int)Math.Pow(a, b), 2, 3)}\n");

            Console.WriteLine("=== Завдання 3: Узагальнення обробки списку ===");
            List<int> data3 = new List<int> { 1, 2, 3, 4 };
            Console.WriteLine($"transform(x => x * 2): [{string.Join(", ", Transform(data3, x => x * 2))}]\n");

            Console.WriteLine("=== Завдання 4: Універсальна функція обробки ===");
            List<int> data4 = new List<int> { 1, 2, 3, 4, 5, 6 };
            List<int> processed = Process(data4, x => x * x, x => x % 2 == 0); 
            Console.WriteLine($"Парні в квадраті: [{string.Join(", ", processed)}]\n");

            Console.WriteLine("=== Завдання 5 та 6: Map та Filter ===");
            List<int> mapped = MapCustom(x => x * 10, data4);
            List<int> filtered = FilterCustom(x => x > 3, data4);
            Console.WriteLine($"map_custom (x * 10): [{string.Join(", ", mapped)}]");
            Console.WriteLine($"filter_custom (x > 3): [{string.Join(", ", filtered)}]\n");

            Console.WriteLine("=== Завдання 7 та 8: Reduce та Комбінування ===");
            int reducedCombined = ReduceCustom(
                (acc, x) => acc + x,
                MapCustom(x => x * x, new List<int> { 1, 2, 3, 4 }),
                0
            );
            Console.WriteLine($"Сума квадратів списку [1,2,3,4]: {reducedCombined}\n");

            Console.WriteLine("=== Завдання 9: Генератор функцій ===");
            UnaryOperation times5 = Multiplier(5);
            Console.WriteLine($"times5(4): {times5(4)}\n");

            Console.WriteLine("=== Завдання 10: Closure ===");
            PredicateOperation greaterThan10 = MakeFilter(10);
            Console.WriteLine($"greater_than_10(15): {greaterThan10(15)}");
            Console.WriteLine($"greater_than_10(5): {greaterThan10(5)}\n");

            Console.WriteLine("=== Завдання 11: Compose ===");
            UnaryOperation add2 = x => x + 2;
            UnaryOperation mul3 = x => x * 3;
            UnaryOperation composed = Compose(add2, mul3); 
            Console.WriteLine($"compose(add2, mul3)(5) [спочатку *3, потім +2]: {composed(5)}\n");

            Console.WriteLine("=== Завдання 12: Розширена композиція ===");
            UnaryOperation minus1 = x => x - 1;
            UnaryOperation composeMany = ComposeMany(add2, mul3, minus1);
            Console.WriteLine($"compose_many(add2, mul3, minus1)(4): {composeMany(4)}\n");

            Console.WriteLine("=== Завдання 13: Pipeline ===");
            List<int> pipeData = new List<int> { 1, 2, 3, 4, 5 };
            List<int> pipelineResult = Pipeline(
                pipeData,
                xs => FilterCustom(x => x % 2 == 0, xs),
                xs => MapCustom(x => x * x, xs)         
            );
            Console.WriteLine($"pipeline (filter even -> map square): [{string.Join(", ", pipelineResult)}]\n");

            Console.ReadLine();
        }
    }
}