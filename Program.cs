using System;
using System.Collections.Generic;

namespace FPErrorHandling
{
    public delegate R CustomFunc<T, R>(T arg);

    #region Завдання 3-5: Реалізація Option
    public abstract class Option<T>
    {
        public abstract Option<R> Map<R>(CustomFunc<T, R> func);
    }

    public class Some<T> : Option<T>
    {
        public T Value { get; }
        public Some(T value) => Value = value;

        public override Option<R> Map<R>(CustomFunc<T, R> func) => new Some<R>(func(Value));
        public override string ToString() => $"Some({Value})";
    }

    public class Nothing<T> : Option<T>
    {
        public override Option<R> Map<R>(CustomFunc<T, R> func) => new Nothing<R>();
        public override string ToString() => "Nothing";
    }
    #endregion

    #region Завдання 7-10: Реалізація Result
    public abstract class Result<T>
    {
        public abstract Result<R> Map<R>(CustomFunc<T, R> func);
        public abstract Result<R> FlatMap<R>(CustomFunc<T, Result<R>> func);
    }

    public class Ok<T> : Result<T>
    {
        public T Value { get; }
        public Ok(T value) => Value = value;

        public override Result<R> Map<R>(CustomFunc<T, R> func) => new Ok<R>(func(Value));
        public override Result<R> FlatMap<R>(CustomFunc<T, Result<R>> func) => func(Value);
        public override string ToString() => $"Ok({Value})";
    }

    public class Error<T> : Result<T>
    {
        public string Message { get; }
        public Error(string message) => Message = message;

        public override Result<R> Map<R>(CustomFunc<T, R> func) => new Error<R>(Message);
        public override Result<R> FlatMap<R>(CustomFunc<T, Result<R>> func) => new Error<R>(Message);
        public override string ToString() => $"Error(\"{Message}\")";
    }
    #endregion

    class Program
    {
        #region Завдання 2: Safe-функція (через Tuple)
        static (string status, object result) SafeDivideTuple(double a, double b)
        {
            if (b == 0) return ("error", "division by zero");
            return ("ok", a / b);
        }
        #endregion

        #region Завдання 4: Safe-функція з Option
        static Option<double> SafeDivideOption(double a, double b)
        {
            if (b == 0) return new Nothing<double>();
            return new Some<double>(a / b);
        }
        #endregion

        #region Завдання 8: Safe-функція з Result
        static Result<double> SafeDivideResult(double a, double b)
        {
            if (b == 0) return new Error<double>("division by zero");
            return new Ok<double>(a / b);
        }
        #endregion

        #region Завдання 13: Обробка файлу
        static Result<string> ReadFile(string name)
        {
            if (name == "data.txt") return new Ok<string>("File content here...");
            return new Error<string>("file not found");
        }
        #endregion

        #region Завдання 15: Допоміжні функції для пайплайну транзакцій
        static Result<int> ParseInt(string s)
        {
            if (int.TryParse(s, out int res)) return new Ok<int>(res);
            return new Error<int>($"Cannot parse '{s}' to int");
        }

        static Result<int> CheckPositive(int x)
        {
            if (x > 0) return new Ok<int>(x);
            return new Error<int>($"Value {x} is not positive");
        }
        #endregion

        static void Main(string[] args)
        {
            Console.WriteLine("=== Завдання 2: Tuple Safe Divide ===");
            Console.WriteLine(SafeDivideTuple(10, 2));
            Console.WriteLine(SafeDivideTuple(10, 0) + "\n");

            Console.WriteLine("=== Завдання 4 & 5: Option & Map ===");
            Option<double> optRes1 = SafeDivideOption(10, 2).Map(x => x * 10);
            Option<double> optRes2 = SafeDivideOption(10, 0).Map(x => x * 10);
            Console.WriteLine($"Успіх + Map: {optRes1}");
            Console.WriteLine($"Помилка + Map: {optRes2}\n");

            Console.WriteLine("=== Завдання 6: Ланцюжок обчислень (Option) ===");
            var chainOpt = SafeDivideOption(10, 2)
                .Map(x => x * 2)
                .Map(x => x + 5);
            Console.WriteLine($"Chain Result: {chainOpt}\n");

            Console.WriteLine("=== Завдання 8, 9, 10: Result, Map, FlatMap ===");
            var resOk = SafeDivideResult(20, 2).Map(x => x * 2);
            Console.WriteLine($"Ok + Map: {resOk}");
            var resFlatMap = SafeDivideResult(20, 2).FlatMap(x => SafeDivideResult(x, 5));
            Console.WriteLine($"Ok + FlatMap: {resFlatMap}\n");

            Console.WriteLine("=== Завдання 11: Pipeline без try/except ===");
            var safePipeline = SafeDivideResult(100, 2)            // Ok(50)
                .Map(x => x + 10)                                  // Ok(60)
                .FlatMap(x => SafeDivideResult(x, 0))              // Error("division by zero")
                .Map(x => x * 1000);                               
            Console.WriteLine($"Pipeline Result: {safePipeline}\n");

            Console.WriteLine("=== Завдання 12: Обробка користувача ===");
            var userMap = new Dictionary<string, string> { { "age", "25" } };
            if (int.TryParse(userMap["age"], out int age))
            {
                string status = age > 18 ? "Adult" : "Minor";
                Console.WriteLine($"Age parsed: {age}, Status: {status}\n");
            }

            Console.WriteLine("=== Завдання 13: Обробка файлу ===");
            Console.WriteLine(ReadFile("data.txt"));
            Console.WriteLine(ReadFile("missing.txt") + "\n");

            Console.WriteLine("=== Завдання 14: Multiple validations ===");
            var user14 = new { Name = "Alice", Age = 17 };
            var errors = new List<string>();
            if (string.IsNullOrEmpty(user14.Name)) errors.Add("Name is empty");
            if (user14.Age < 18) errors.Add("Age < 18");

            if (errors.Count > 0)
                Console.WriteLine($"Errors found: [{string.Join(", ", errors)}]\n");
            else
                Console.WriteLine("User is valid\n");

            Console.WriteLine("=== Завдання 15: Data processing pipeline ===");
            var transactions = new List<string> { "100", "abc", "200" };
            int sum = 0;

            foreach (var tx in transactions)
            {
                Result<int> txResult = ParseInt(tx).FlatMap(CheckPositive);

                if (txResult is Ok<int> ok)
                {
                    sum += ok.Value;
                    Console.WriteLine($"Transaction processed: {ok.Value}");
                }
                else if (txResult is Error<int> err)
                {
                    Console.WriteLine($"Transaction failed: {err.Message}");
                }
            }
            Console.WriteLine($"Total valid sum: {sum}");

            Console.ReadLine();
        }
    }
}