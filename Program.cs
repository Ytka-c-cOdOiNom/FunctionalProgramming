using System;
using System.Collections.Generic;
using System.Linq;

namespace FirstClassFunctions
{
    public delegate int UnaryOperation(int x);
    public delegate int BinaryOperation(int a, int b);
    public delegate List<int> ListOperation(List<int> data);
    public delegate decimal FinancialOperation(decimal amount);
    public delegate int EngineOperation(params int[] args);

    class Program
    {
        #region Функції для Завдань 1-3
        static int Square(int x) { return x * x; }
        static int AddOne(int x) { return x + 1; }
        static int DoubleNumber(int x) { return x * 2; }
        #endregion

        #region Функції для Завдання 4
        static int Add(int a, int b) { return a + b; }
        static int Multiply(int a, int b) { return a * b; }
        static int Subtract(int a, int b) { return a - b; }
        #endregion

        #region Завдання 3: Універсальна функція
        static int Apply(UnaryOperation func, int x)
        {
            return func(x);
        }
        #endregion

        #region Завдання 4: Калькулятор через функції
        static int Calculate(BinaryOperation operation, int a, int b)
        {
            return operation(a, b);
        }
        #endregion

        #region Завдання 5: Map-подібна функція
        static List<int> MapCustom(UnaryOperation func, List<int> data)
        {
            List<int> result = new List<int>();
            foreach (var item in data)
            {
                result.Add(func(item));
            }
            return result;
        }
        #endregion

        #region Завдання 6 та 7: Генератор функцій та Closure
        static UnaryOperation Multiplier(int n)
        {
            return delegate (int x) { return x * n; };
        }

        static UnaryOperation MakeAdder(int n)
        {
            return x => x + n;
        }
        #endregion

        #region Завдання 9: Динамічний вибір алгоритму
        static List<int> SortAsc(List<int> data)
        {
            var list = new List<int>(data);
            list.Sort();
            return list;
        }

        static List<int> SortDesc(List<int> data)
        {
            var list = new List<int>(data);
            list.Sort();
            list.Reverse();
            return list;
        }
        #endregion

        #region Завдання 10: Побудова pipeline
        static List<int> Pipeline(List<int> data, List<ListOperation> steps)
        {
            List<int> currentData = new List<int>(data);
            foreach (var step in steps)
            {
                currentData = step(currentData);
            }
            return currentData;
        }
        #endregion

        #region Завдання 11: Обробка даних
        static List<int> Process(List<int> data, ListOperation func)
        {
            return func(data);
        }
        #endregion

        #region Завдання 12: Обробка транзакцій
        static decimal ApplyTax(decimal amount) { return amount * 1.20m; } // +20%
        static decimal ApplyDiscount(decimal amount) { return amount * 0.90m; } // -10%
        static List<decimal> ProcessTransactions(List<decimal> transactions, FinancialOperation taxFunc, FinancialOperation discountFunc)
        {
            List<decimal> result = new List<decimal>();
            foreach (var t in transactions)
            {
                decimal withTax = taxFunc(t);
                decimal finalAmount = discountFunc(withTax);
                result.Add(finalAmount);
            }
            return result;
        }
        #endregion

        #region Завдання 13: Rule Engine
        static int ApplyRules(int value, List<UnaryOperation> rules)
        {
            int currentValue = value;
            foreach (var rule in rules)
            {
                currentValue = rule(currentValue);
            }
            return currentValue;
        }
        #endregion

        static void Main(string[] args)
        {
            Console.WriteLine("=== Завдання 1. Присвоєння функції змінній ===");
            UnaryOperation f = Square;
            Console.WriteLine($"f(5) = {f(5)}\n");

            Console.WriteLine("=== Завдання 2. Список функцій ===");
            List<UnaryOperation> operationsList = new List<UnaryOperation> { AddOne, DoubleNumber, Square };
            int val10 = 10;
            Console.Write($"Для числа 10 застосовуємо список функцій: ");
            foreach (var op in operationsList)
            {
                Console.Write($"{op(val10)} ");
            }
            Console.WriteLine("\n");

            Console.WriteLine("=== Завдання 3. Універсальна функція ===");
            Console.WriteLine($"Apply(Square, 4) = {Apply(Square, 4)}");
            Console.WriteLine($"Apply(DoubleNumber, 4) = {Apply(DoubleNumber, 4)}\n");

            Console.WriteLine("=== Завдання 4. Калькулятор через функції ===");
            Console.WriteLine($"Calculate(Add, 10, 5) = {Calculate(Add, 10, 5)}");
            Console.WriteLine($"Calculate(Multiply, 10, 5) = {Calculate(Multiply, 10, 5)}");
            Console.WriteLine($"Calculate(Subtraction, 10, 5) = {Calculate(Subtract, 10, 5)}\n");

            Console.WriteLine("=== Завдання 5. Map-подібна функція ===");
            List<int> mapData = new List<int> { 1, 2, 3 };
            List<int> mappedResult = MapCustom(x => x * x, mapData);
            Console.WriteLine($"map_custom(x*x, [1,2,3]) = [{string.Join(", ", mappedResult)}]\n");

            Console.WriteLine("=== Завдання 6. Генератор функцій ===");
            UnaryOperation times3 = Multiplier(3);
            Console.WriteLine($"times3(5) = {times3(5)}\n");

            Console.WriteLine("=== Завдання 7. Closure ===");
            UnaryOperation add10 = MakeAdder(10);
            Console.WriteLine($"add10(5) = {add10(5)}\n");

            Console.WriteLine("=== Завдання 8. Таблиця операцій ===");
            Dictionary<string, BinaryOperation> operations = new Dictionary<string, BinaryOperation>
            {
                { "+", Add },
                { "-", Subtract },
                { "*", Multiply },
                { "/", (a, b) => a / b }
            };
            Console.WriteLine($"operations[\"+\"](2,3) = {operations["+"](2, 3)}");
            Console.WriteLine($"operations[\"-\"](2,3) = {operations["-"](2, 3)}\n");

            Console.WriteLine("=== Завдання 9. Динамічний вибір алгоритму ===");
            Dictionary<string, ListOperation> strategies = new Dictionary<string, ListOperation>
            {
                { "asc", SortAsc },
                { "desc", SortDesc }
            };
            List<int> unsorted = new List<int> { 3, 1, 4, 2 };
            Console.WriteLine($"Сортування ASC: [{string.Join(", ", strategies["asc"](unsorted))}]");
            Console.WriteLine($"Сортування DESC: [{string.Join(", ", strategies["desc"](unsorted))}]\n");

            Console.WriteLine("=== Завдання 10. Побудова pipeline ===");
            List<int> pipeData = new List<int> { 1, 2, 3, 4 };
            List<ListOperation> steps = new List<ListOperation>
            {
                list => list.Where(x => x % 2 == 0).ToList(), 
                list => list.Select(x => x * x).ToList()
            };
            Console.WriteLine($"Pipeline result: [{string.Join(", ", Pipeline(pipeData, steps))}]\n");

            Console.WriteLine("=== Завдання 11. Обробка даних ===");
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
            List<int> processed = Process(numbers, list => list.Select(x => x * 10).ToList());
            Console.WriteLine($"Process (множення списку на 10): [{string.Join(", ", processed)}]\n");

            Console.WriteLine("=== Завдання 12. Обробка транзакцій ===");
            List<decimal> transactions = new List<decimal> { 100m, 200m, 300m };
            List<decimal> resultTransactions = ProcessTransactions(transactions, ApplyTax, ApplyDiscount);
            Console.WriteLine($"Фінальні суми: [{string.Join(", ", resultTransactions)}]\n");

            Console.WriteLine("=== Завдання 13. Rule Engine ===");
            List<UnaryOperation> rules = new List<UnaryOperation>
            {
                x => x + 10,
                x => x * 2,
                x => x - 5
            };
            int initialValue = 5;
            Console.WriteLine($"Застосування правил до 5: {ApplyRules(initialValue, rules)}\n");

            Console.WriteLine("=== Завдання 14. Functional Calculator Engine ===");
            Dictionary<string, EngineOperation> engine = new Dictionary<string, EngineOperation>
            {
                { "add", args => args[0] + args[1] },
                { "mul", args => args[0] * args[1] },
                { "square", args => args[0] * args[0] }
            };

            Console.WriteLine($"engine[\"add\"](10, 20) = {engine["add"](10, 20)}");
            Console.WriteLine($"engine[\"square\"](7) = {engine["square"](7)}");
            Console.WriteLine($"engine[\"multiply\"](2, 3) = {engine["mul"](2, 3)}");

            Console.ReadLine();
        }
    }
}