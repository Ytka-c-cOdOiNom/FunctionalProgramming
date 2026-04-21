using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace FunctionalProgrammingTasks
{
    public record User(string Name, int Age);
    public record Transaction(decimal Amount, string Currency);
    public record Order(ImmutableList<decimal> Items, decimal Discount);

    public static class FunctionalTasks
    {
        #region Завдання 2: Рефакторинг у чисті функції
        public static decimal CalculatePrice(decimal price, decimal taxRate) =>
            price * (1 + taxRate);
        #endregion

        #region Завдання 3: Functional Core / Imperative Shell
        public static decimal CalculateOrderTotalCore(IEnumerable<decimal> items) =>
            items.Sum() * 1.2m;
        public static decimal ProcessOrderShell(IEnumerable<decimal> items)
        {
            Console.WriteLine("Processing order...");
            return CalculateOrderTotalCore(items);
        }
        #endregion

        #region Завдання 4: Заборонити мутацію
        public static IEnumerable<T> AddItem<T>(IEnumerable<T> items, T item) =>
            items.Append(item);
        #endregion

        #region Завдання 5: Immutable update
        public static User UpdateAge(User user, int newAge) =>
            user with { Age = newAge };
        #endregion

        #region Завдання 6: Сортування без мутації
        public static IEnumerable<int> SortNumbers(IEnumerable<int> nums) =>
            nums.OrderBy(x => x);
        #endregion

        #region Завдання 7: Pipeline без мутації
        public static IEnumerable<int> ProcessNumbersPipeline(IEnumerable<int> data) =>
            data.Where(x => x % 2 == 0)   //парні
                .Select(x => x * x);      //квадрат
        #endregion

        #region Завдання 9: Рефакторинг у referential transparency
        public static bool IsMorning(int currentHour) =>
            currentHour < 12;
        #endregion

        #region Завдання 11: Чистий pipeline обробки даних
        public static decimal ProcessTransactions(IEnumerable<Transaction> transactions, decimal exchangeRate) =>
            transactions
                .Where(t => t.Currency == "USD")             //USD
                .Select(t => t.Amount * exchangeRate)        //Конвертація
                .Sum();                                      //Сума
        #endregion

        #region Завдання 12: Functional transformation engine
        public static T PipelineEngine<T>(T data, params Func<T, T>[] steps) =>
            steps.Aggregate(data, (current, step) => step(current));
        #endregion

        #region Завдання 13: Обробка замовлення
        public static decimal CalcSum(Order order) => order.Items.Sum();
        public static decimal ApplyDiscount(decimal sum, decimal discount) => sum - (sum * discount);
        public static decimal ApplyTax(decimal sum, decimal taxRate) => sum * (1 + taxRate);
        #endregion

        #region Завдання 14: Memoization
        public static Func<T, R> Memoize<T, R>(Func<T, R> func) where T : notnull
        {
            var cache = new Dictionary<T, R>();
            return arg =>
            {
                if (cache.TryGetValue(arg, out R value)) return value;

                R result = func(arg);
                cache[arg] = result;
                return result;
            };
        }
        #endregion
    }

    #region Завдання 15: Immutable state history
    public class StateHistory<T>
    {
        private readonly ImmutableStack<T> _history;
        public T CurrentState => _history.Peek();

        private StateHistory(ImmutableStack<T> history) => _history = history;

        public static StateHistory<T> Init(T initialState) =>
            new StateHistory<T>(ImmutableStack.Create(initialState));
        public StateHistory<T> Push(T newState) =>
            new StateHistory<T>(_history.Push(newState));
        public StateHistory<T> Undo()
        {
            var previousStack = _history.Pop();
            if (previousStack.IsEmpty)
                return this;

            return new StateHistory<T>(previousStack);
        }
    }
    #endregion

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Завдання 4 & 6 & 7: Колекції без мутацій ===");
            var data = new List<int> { 5, 2, 8, 1, 4, 6 };
            var addedData = FunctionalTasks.AddItem(data, 99);
            var sortedData = FunctionalTasks.SortNumbers(data);
            var pipelineData = FunctionalTasks.ProcessNumbersPipeline(data);

            Console.WriteLine($"Оригінал: {string.Join(", ", data)}");
            Console.WriteLine($"Додано 99: {string.Join(", ", addedData)}");
            Console.WriteLine($"Відсортовано: {string.Join(", ", sortedData)}");
            Console.WriteLine($"Pipeline (парні в квадраті): {string.Join(", ", pipelineData)}\n");

            Console.WriteLine("=== Завдання 5: Immutable Update (Records) ===");
            var user1 = new User("Alice", 25);
            var user2 = FunctionalTasks.UpdateAge(user1, 26);
            Console.WriteLine($"Original: {user1} | Updated: {user2}\n");

            Console.WriteLine("=== Завдання 11: Transaction Pipeline ===");
            var transactions = new List<Transaction>
            {
                new Transaction(100, "USD"),
                new Transaction(200, "EUR"),
                new Transaction(150, "USD")
            };
            decimal totalUah = FunctionalTasks.ProcessTransactions(transactions, 44.11m);
            Console.WriteLine($"Total in UAH (Rate 44.11): {totalUah}\n");

            Console.WriteLine("=== Завдання 12 & 13: Transformation Engine & Order ===");
            var order = new Order(ImmutableList.Create(100m, 200m, 300m), 0.1m);

            decimal finalPrice = FunctionalTasks.PipelineEngine(
                FunctionalTasks.CalcSum(order),
                sum => FunctionalTasks.ApplyDiscount(sum, order.Discount),
                sum => FunctionalTasks.ApplyTax(sum, 0.2m)
            );
            Console.WriteLine($"Final Order Price: {finalPrice}\n");

            Console.WriteLine("=== Завдання 14: Memoization ===");
            Func<int, int> slowSquare = x => {
                Console.WriteLine($"   [Обчислення для {x} ...]");
                return x * x;
            };
            var memoizedSquare = FunctionalTasks.Memoize(slowSquare);
            Console.WriteLine($"Виклик 1 (число 5): {memoizedSquare(5)}");
            Console.WriteLine($"Виклик 2 (число 5 - бере з кешу): {memoizedSquare(5)}\n");

            Console.WriteLine("=== Завдання 15: Immutable State History ===");
            var history = StateHistory<string>.Init("state0");
            history = history.Push("state1");
            history = history.Push("state2");
            history = history.Push("state3");

            Console.WriteLine($"Поточний: {history.CurrentState}");
            history = history.Undo();
            Console.WriteLine($"Після Undo: {history.CurrentState}");
            history = history.Undo();
            Console.WriteLine($"Після другого Undo: {history.CurrentState}");

            Console.ReadLine();
        }
    }
}