using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace DecoratorsAndMiddleware
{
    public delegate void EmptyDelegate();
    public delegate string StringDelegate(string s);
    public delegate double MathDelegate(double a, double b);
    public delegate object GenericArgsDelegate(params object[] args);
    public record User(string Name, bool IsAuthenticated);
    public record Request(User Caller, double Value, Dictionary<string, object> Data);
    public record Response(string Status, string Body);

    public delegate Response RequestHandler(Request req);
    public delegate RequestHandler Middleware(RequestHandler next); 

    class Program
    {
        #region Завдання 1: Функція, що повертає функцію
        static EmptyDelegate Outer()
        {
            EmptyDelegate inner = () => Console.WriteLine("Hello from inner");
            return inner;
        }
        #endregion

        #region Завдання 2 & 3: Ручне обгортання та Logger
        static StringDelegate GreetBase = name => $"Hello, {name}";

        static StringDelegate GreetWrapper(StringDelegate func)
        {
            return name =>
            {
                Console.WriteLine("Before function call");
                string result = func(name);
                Console.WriteLine("After function call");
                return result;
            };
        }

        static MathDelegate LoggerDecorator(MathDelegate func)
        {
            return (a, b) =>
            {
                Console.WriteLine($"[Logger] Calling function with args: {a}, {b}");
                double res = func(a, b);
                Console.WriteLine($"[Logger] Result: {res}");
                return res;
            };
        }
        #endregion

        #region Завдання 4: Декоратор вимірювання часу (Timer)
        static EmptyDelegate TimerDecorator(EmptyDelegate func)
        {
            return () =>
            {
                var watch = Stopwatch.StartNew();
                func();
                watch.Stop();
                Console.WriteLine($"[Timer] Час виконання: {watch.ElapsedMilliseconds} мс");
            };
        }
        #endregion

        #region Завдання 5: Перевірка аргументів (positive_only)
        static MathDelegate PositiveOnlyDecorator(MathDelegate func)
        {
            return (a, b) =>
            {
                if (a < 0 || b < 0)
                {
                    Console.WriteLine("[PositiveOnly] Помилка: аргументи мають бути додатними!");
                    return double.NaN;
                }
                return func(a, b);
            };
        }
        #endregion

        #region Завдання 6 & 7: *args, **kwargs та Метадані
        static GenericArgsDelegate DebugArgsDecorator(GenericArgsDelegate func)
        {
            return args =>
            {
                Console.WriteLine($"[DebugArgs] Позиційні аргументи: {string.Join(", ", args)}");
                return func(args);
            };
        }
        static void PrintMetadata(MathDelegate func)
        {
            Console.WriteLine($"Ім'я функції у делегаті: {func.Method.Name}");
        }
        #endregion

        #region Завдання 8: Параметризований декоратор (repeat)
        static Func<EmptyDelegate, EmptyDelegate> Repeat(int n)
        {
            return func => () =>
            {
                for (int i = 0; i < n; i++) func();
            };
        }
        #endregion

        #region Завдання 9: Параметризований логер
        static Func<EmptyDelegate, EmptyDelegate> LogWithPrefix(string prefix)
        {
            return func => () =>
            {
                Console.WriteLine($"[{prefix}] Start");
                func();
                Console.WriteLine($"[{prefix}] Done");
            };
        }
        #endregion

        #region Завдання 15: Rate limiting (Замикання)
        static Func<StringDelegate, StringDelegate> LimitCalls(int limit)
        {
            return func =>
            {
                int count = 0; 
                return arg =>
                {
                    if (count >= limit) return "Call limit exceeded";
                    count++;
                    return func(arg);
                };
            };
        }
        #endregion

        #region Завдання 16: Кешування
        static StringDelegate SimpleCache(StringDelegate func)
        {
            var cache = new Dictionary<string, string>(); 
            return arg =>
            {
                if (cache.ContainsKey(arg))
                {
                    Console.WriteLine("[Cache] Повернення з кешу");
                    return cache[arg];
                }
                Console.WriteLine("[Cache] Calculating...");
                string res = func(arg);
                cache[arg] = res;
                return res;
            };
        }
        #endregion

        #region Завдання 18 & 19: Трансформація та Композиція
        static StringDelegate ToUppercaseResult(StringDelegate func)
        {
            return arg => func(arg).ToUpper();
        }
        static Func<StringDelegate, StringDelegate> ComposeDecorators(
            Func<StringDelegate, StringDelegate> d1,
            Func<StringDelegate, StringDelegate> d2)
        {
            return func => d1(d2(func));
        }
        #endregion

        #region Завдання 10 - 14, 17, 20: Functional Request Processing Engine (Middleware)

        static Response BaseHandler(Request req)
        {
            return new Response("OK", $"Processed value: {req.Value}");
        }
        static RequestHandler HandleRequestMiddleware(RequestHandler next)
        {
            return req =>
            {
                Console.WriteLine("Before request");
                var res = next(req);
                Console.WriteLine("After request");
                return res;
            };
        }
        static RequestHandler RequireAuthMiddleware(RequestHandler next)
        {
            return req =>
            {
                if (!req.Caller.IsAuthenticated) return new Response("Error", "Access denied");
                return next(req);
            };
        }
        static RequestHandler HandleErrorsMiddleware(RequestHandler next)
        {
            return req =>
            {
                try
                {
                    return next(req);
                }
                catch (Exception ex)
                {
                    return new Response("Error", $"Friendly error: {ex.Message}");
                }
            };
        }
        static RequestHandler ValidatePositiveMiddleware(RequestHandler next)
        {
            return req =>
            {
                if (req.Value < 0) return new Response("Error", "Value must be positive");
                return next(req);
            };
        }
        static RequestHandler RequestLoggerMiddleware(RequestHandler next)
        {
            return req =>
            {
                Console.WriteLine($"[SysLog] Request from {req.Caller.Name} for value {req.Value}");
                return next(req);
            };
        }

        #endregion

        static void Main()
        {
            Console.WriteLine("=== Завдання 1: Функція, що повертає функцію ===");
            var myInner = Outer();
            myInner(); 
            Console.WriteLine();

            Console.WriteLine("=== Завдання 2: Ручне обгортання ===");
            var wrappedGreet = GreetWrapper(GreetBase);
            Console.WriteLine(wrappedGreet("Alice"));
            Console.WriteLine();

            Console.WriteLine("=== Завдання 3: Декоратор логування ===");
            MathDelegate square = (a, _) => a * a; 
            var loggedSquare = LoggerDecorator(square);
            loggedSquare(5, 0);
            Console.WriteLine();

            Console.WriteLine("=== Завдання 4: Вимірювання часу ===");
            EmptyDelegate slowFunc = () => { long t = 0; for (int i = 0; i < 100000000; i++) t += i; };
            var timedSlow = TimerDecorator(slowFunc);
            timedSlow();
            Console.WriteLine();

            Console.WriteLine("=== Завдання 5 & 13: Комбінування (Logger + PositiveOnly) ===");
            MathDelegate multiply = (a, b) => a * b;
            var safeLoggedMultiply = PositiveOnlyDecorator(LoggerDecorator(multiply));
            safeLoggedMultiply(2, 3);
            safeLoggedMultiply(-2, 3);
            Console.WriteLine();

            Console.WriteLine("=== Завдання 7: Збереження метаданих ===");
            PrintMetadata(square); 
            PrintMetadata(loggedSquare); 
            Console.WriteLine();

            Console.WriteLine("=== Завдання 8: Repeat ===");
            EmptyDelegate sayHi = () => Console.WriteLine("Hi!");
            var repeat3 = Repeat(3)(sayHi);
            repeat3();
            Console.WriteLine();

            Console.WriteLine("=== Завдання 9: Parameterized Logger ===");
            var warnLogger = LogWithPrefix("WARNING")(() => Console.WriteLine("Doing task"));
            warnLogger();
            Console.WriteLine();

            Console.WriteLine("=== Завдання 15: Rate limiting ===");
            StringDelegate ping = _ => "pong";
            var limitedPing = LimitCalls(3)(ping);
            for (int i = 0; i < 5; i++) Console.WriteLine(limitedPing("test"));
            Console.WriteLine();

            Console.WriteLine("=== Завдання 16: Кешування ===");
            StringDelegate heavyCalc = arg => arg + "_processed";
            var cachedCalc = SimpleCache(heavyCalc);
            cachedCalc("data1"); 
            cachedCalc("data1"); 
            Console.WriteLine();

            Console.WriteLine("=== Завдання 18 & 19: Трансформація та Compose ===");
            var toUpper = ToUppercaseResult(GreetBase);
            Console.WriteLine(toUpper("Bob"));

            Func<StringDelegate, StringDelegate> addQuotes = func => arg => $"\"{func(arg)}\"";
            var composedStringDecs = ComposeDecorators(addQuotes, ToUppercaseResult);
            var superGreet = composedStringDecs(GreetBase);
            Console.WriteLine(superGreet("Charlie")); 
            Console.WriteLine();


            Console.WriteLine("=== Завдання 10-14, 17, 20: Functional Request Processing Engine ===");
            RequestHandler pipeline =
                RequestLoggerMiddleware(
                    RequireAuthMiddleware(
                        ValidatePositiveMiddleware(
                            HandleErrorsMiddleware(
                                BaseHandler
                            )
                        )
                    )
                );

            var validUser = new User("Admin", true);
            var guestUser = new User("Guest", false);
            var reqData = new Dictionary<string, object>();

            Console.WriteLine("-> Сценарій 1: Авторизований і коректні дані");
            var res1 = pipeline(new Request(validUser, 100, reqData));
            Console.WriteLine($"{res1.Status}: {res1.Body}\n");

            Console.WriteLine("-> Сценарій 2: Неавторизований");
            var res2 = pipeline(new Request(guestUser, 100, reqData));
            Console.WriteLine($"{res2.Status}: {res2.Body}\n");

            Console.WriteLine("-> Сценарій 3: Від'ємне значення (Валідація)");
            var res3 = pipeline(new Request(validUser, -50, reqData));
            Console.WriteLine($"{res3.Status}: {res3.Body}\n");

            Console.WriteLine("-> Сценарій 4: Помилка всередині (Симуляція падіння)");
            RequestHandler crashHandler = req => throw new Exception("Database exploded!");
            RequestHandler crashPipeline = RequestLoggerMiddleware(HandleErrorsMiddleware(crashHandler));
            var res4 = crashPipeline(new Request(validUser, 10, reqData));
            Console.WriteLine($"{res4.Status}: {res4.Body}\n");

            Console.ReadLine();
        }
    }
}