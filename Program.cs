using System;
using System.Collections.Generic;

namespace MapFilterReduceTasks
{
    public delegate R CustomMapDelegate<T, R>(T item);
    public delegate bool CustomFilterDelegate<T>(T item);
    public delegate TAcc CustomReduceDelegate<T, TAcc>(TAcc accumulator, T item);
    public delegate T CustomReduceNoSeedDelegate<T>(T accumulator, T item);
    public delegate object PipelineStep(object data); 
    public static class FP
    {
        public static List<R> Map<T, R>(IEnumerable<T> source, CustomMapDelegate<T, R> mapper)
        {
            var result = new List<R>();
            foreach (var item in source) result.Add(mapper(item));
            return result;
        }

        public static List<T> Filter<T>(IEnumerable<T> source, CustomFilterDelegate<T> predicate)
        {
            var result = new List<T>();
            foreach (var item in source) if (predicate(item)) result.Add(item);
            return result;
        }

        public static TAcc Reduce<T, TAcc>(IEnumerable<T> source, TAcc seed, CustomReduceDelegate<T, TAcc> reducer)
        {
            TAcc accumulator = seed;
            foreach (var item in source) accumulator = reducer(accumulator, item);
            return accumulator;
        }
        public static T Reduce<T>(IEnumerable<T> source, CustomReduceNoSeedDelegate<T> reducer)
        {
            using var enumerator = source.GetEnumerator();
            if (!enumerator.MoveNext()) throw new InvalidOperationException("Послідовність порожня");

            T accumulator = enumerator.Current;
            while (enumerator.MoveNext()) accumulator = reducer(accumulator, enumerator.Current);
            return accumulator;
        }
    }
    public record User(string Name, int Age);
    public record Order(int Id, List<int> Items);
    public record Product(string Name, double Price);
    public record Transaction(double Amount, string Currency);

    class Program
    {
        static int SquareInt(int x) => x * x;
        static int DoubleInt(int x) => x * 2;
        static string StringifyInt(int x) => x.ToString();

        static void Main()
        {
            Console.WriteLine("========== Завдання 1: Перетворення списку (map) ==========");
            var nums1 = new List<int> { 1, 2, 3, 4, 5 };
            Console.WriteLine($"Квадрати (lambda): [{string.Join(", ", FP.Map(nums1, x => x * x))}]");
            Console.WriteLine($"Подвоєння (func): [{string.Join(", ", FP.Map(nums1, DoubleInt))}]");
            Console.WriteLine($"Рядки (func): [{string.Join(", ", FP.Map(nums1, StringifyInt).Select(x => $"\"{x}\""))}]\n");

            Console.WriteLine("========== Завдання 2: Фільтрація (filter) ==========");
            var nums2 = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            Console.WriteLine($"Парні: [{string.Join(", ", FP.Filter(nums2, x => x % 2 == 0))}]");
            Console.WriteLine($"Більше 5: [{string.Join(", ", FP.Filter(nums2, x => x > 5))}]");
            Console.WriteLine($"Кратні 3: [{string.Join(", ", FP.Filter(nums2, x => x % 3 == 0))}]\n");

            Console.WriteLine("========== Завдання 3: Агрегація (reduce) ==========");
            var nums3 = new List<int> { 1, 2, 3, 4, 5 };
            Console.WriteLine($"Сума: {FP.Reduce(nums3, 0, (acc, x) => acc + x)}");
            Console.WriteLine($"Добуток: {FP.Reduce(nums3, 1, (acc, x) => acc * x)}");
            Console.WriteLine($"Максимум: {FP.Reduce(nums3, (acc, x) => x > acc ? x : acc)}");
            Console.WriteLine($"Мінімум: {FP.Reduce(nums3, (acc, x) => x < acc ? x : acc)}\n");

            Console.WriteLine("========== Завдання 4: Map + Filter ==========");
            var nums4 = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
            var evens = FP.Filter(nums4, x => x % 2 == 0);
            var squaredEvens = FP.Map(evens, x => x * x);
            Console.WriteLine($"Парні в квадраті: [{string.Join(", ", squaredEvens)}]\n");

            Console.WriteLine("========== Завдання 5: Повний pipeline ==========");
            var nums5 = new List<int> { 1, 2, 3, 4, 5, 6 };
            var filtered5 = FP.Filter(nums5, x => x > 2);
            var mapped5 = FP.Map(filtered5, x => x * 10);
            var result5 = FP.Reduce(mapped5, 0, (acc, x) => acc + x);
            Console.WriteLine($"Pipeline (Filter > 2 -> Map * 10 -> Sum): {result5}\n");

            Console.WriteLine("========== Завдання 6: Обробка користувачів ==========");
            var users = new List<User> {
                new User("Alice", 25), new User("Bob", 35), new User("Charlie", 30)
            };
            Console.WriteLine($"Імена: [{string.Join(", ", FP.Map(users, u => u.Name))}]");
            Console.WriteLine($"Старші за 30: [{string.Join(", ", FP.Map(FP.Filter(users, u => u.Age > 30), u => u.Name))}]");
            double avgAge = FP.Reduce(users, 0.0, (acc, u) => acc + u.Age) / users.Count;
            Console.WriteLine($"Середній вік: {avgAge}\n");

            Console.WriteLine("========== Завдання 7: Перетворення структури ==========");
            var transformedUsers = FP.Map(users, u => $"\"{u.Name} ({u.Age})\"");
            Console.WriteLine($"Структура: [{string.Join(", ", transformedUsers)}]\n");

            Console.WriteLine("========== Завдання 8: Обробка замовлень ==========");
            var orders = new List<Order> {
                new Order(1, new List<int> { 100, 200 }),
                new Order(2, new List<int> { 50, 50, 50 })
            };
            var orderSums = FP.Map(orders, o => FP.Reduce(o.Items, 0, (acc, i) => acc + i));
            Console.WriteLine($"Суми замовлень: [{string.Join(", ", orderSums)}]");
            var totalOrdersSum = FP.Reduce(orderSums, 0, (acc, s) => acc + s);
            Console.WriteLine($"Загальна сума всіх: {totalOrdersSum}");
            var maxOrder = FP.Reduce(orders, (acc, o) =>
                FP.Reduce(o.Items, 0, (a, i) => a + i) > FP.Reduce(acc.Items, 0, (a, i) => a + i) ? o : acc);
            Console.WriteLine($"ID максимального замовлення: {maxOrder.Id}\n");

            Console.WriteLine("========== Завдання 9: Flatten список ==========");
            var nestedData = new List<List<int>> {
                new List<int> { 1, 2 }, new List<int> { 3, 4 }, new List<int> { 5 }
            };
            var flattened = FP.Reduce(nestedData, new List<int>(), (acc, list) => {
                acc.AddRange(list); return acc;
            });
            Console.WriteLine($"Flatten: [{string.Join(",", flattened)}]\n");

            Console.WriteLine("========== Завдання 10: Обробка тексту ==========");
            var words = new List<string> { "apple", "banana", "kiwi" };
            Console.WriteLine($"Upper: [{string.Join(", ", FP.Map(words, w => w.ToUpper()))}]");
            Console.WriteLine($"Length > 4: [{string.Join(", ", FP.Filter(words, w => w.Length > 4))}]");
            Console.WriteLine($"Total chars: {FP.Reduce(words, 0, (acc, w) => acc + w.Length)}\n");

            Console.WriteLine("========== Завдання 11: Аналіз продажів ==========");
            var sales = new List<double> { 100, 200, 300, 400 };
            var discountedSales = FP.Map(sales, s => s * 0.9);
            Console.WriteLine($"Зі знижкою 10%: [{string.Join(", ", discountedSales)}]");
            Console.WriteLine($"Середній чек: {FP.Reduce(discountedSales, 0.0, (acc, s) => acc + s) / discountedSales.Count}");
            Console.WriteLine($"Макс покупка: {FP.Reduce(discountedSales, (acc, s) => s > acc ? s : acc)}\n");

            Console.WriteLine("========== Завдання 12: Обробка e-commerce ==========");
            var products = new List<Product> {
                new Product("A", 100), new Product("B", 200), new Product("C", 300)
            };
            var discProducts = FP.Map(products, p => new Product(p.Name, p.Price * 0.8)); 
            var expProducts = FP.Filter(discProducts, p => p.Price > 150);
            var finalNames = FP.Map(expProducts, p => p.Name);
            Console.WriteLine($"Товари дорожчі за 150 після знижки: [{string.Join(", ", finalNames)}]\n");

            Console.WriteLine("========== Завдання 13: Functional Data Processing System ==========");
            var transactions = new List<Transaction> {
                new Transaction(100, "USD"), new Transaction(200, "EUR"), new Transaction(50, "USD")
            };
            static object RunPipeline(object data, params PipelineStep[] steps)
            {
                object current = data;
                foreach (var step in steps) current = step(current);
                return current;
            }
            PipelineStep filterUsd = d => FP.Filter((List<Transaction>)d, t => t.Currency == "USD");
            PipelineStep convertToUah = d => FP.Map((List<Transaction>)d, t => t.Amount * 40.0); // Курс 40
            PipelineStep sumAll = d => FP.Reduce((List<double>)d, 0.0, (acc, amt) => acc + amt);

            var finalResult = RunPipeline(transactions, filterUsd, convertToUah, sumAll);
            Console.WriteLine($"Результат пайплайну транзакцій: {finalResult} UAH\n");

            Console.ReadLine();
        }
    }
}