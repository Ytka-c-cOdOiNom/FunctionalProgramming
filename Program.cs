using System;
using System.Collections.Generic;

namespace CurryingAndPartial
{
    public delegate double BinaryDoubleOp(double a, double b);
    public delegate double UnaryDoubleOp(double a);
    public delegate UnaryDoubleOp CurriedBinaryDoubleOp(double a);
    public delegate CurriedBinaryDoubleOp CurriedTernaryDoubleOp(double a);
    public delegate string BinaryStringOp(string a, string b);
    public delegate string UnaryStringOp(string a);
    public delegate UnaryStringOp CurriedBinaryStringOp(string a);
    public delegate string TernaryStringOp(string a, string b, string c);
    public delegate CurriedBinaryStringOp CurriedTernaryStringOp(string a);
    public delegate bool DoublePredicate(double a);
    public delegate void TernaryLogOp(string level, string module, string message);
    public delegate void UnaryLogOp(string message);
    public delegate UnaryStringOp CurriedStringOp(string a);
    public delegate CurriedStringOp CurriedStringOp3(string a);

    class Program
    {
        static UnaryDoubleOp PartialAddFirst(BinaryDoubleOp func, double fixedA) => b => func(fixedA, b);
        static UnaryDoubleOp PartialAddSecond(BinaryDoubleOp func, double fixedB) => a => func(a, fixedB);
        static UnaryStringOp PartialStringFirst(BinaryStringOp func, string fixedA) => b => func(fixedA, b);

        #region Завдання 1: Звичайні функції
        static double Add(double a, double b) => a + b;
        static double Multiply(double a, double b) => a * b;
        static double Power(double baseNum, double exp) => Math.Pow(baseNum, exp);
        #endregion

        #region Завдання 3: Карування додавання
        static CurriedBinaryDoubleOp AddCurried() => a => b => a + b;
        #endregion

        #region Завдання 4: Карування множення
        static CurriedBinaryDoubleOp MultiplyCurried() => a => b => a * b;
        #endregion

        #region Завдання 5: Карування функції з трьома аргументами
        static double Volume(double l, double w, double h) => l * w * h;
        static CurriedTernaryDoubleOp VolumeCurried() => l => w => h => l * w * h;
        #endregion

        #region Завдання 6: Карування рядкових операцій
        static string Message(string prefix, string name) => $"{prefix}: {name}";
        static CurriedBinaryStringOp MessageCurried() => prefix => name => $"{prefix}: {name}";
        #endregion

        #region Завдання 12: Валідатори (перевірки)
        static bool GreaterThan(double limit, double value) => value > limit;
        static CurriedPredicate GreaterThanCurried() => limit => value => value > limit;
        public delegate DoublePredicate CurriedPredicate(double limit);

        static List<double> FilterCustom(DoublePredicate predicate, List<double> data)
        {
            var res = new List<double>();
            foreach (var item in data) if (predicate(item)) res.Add(item);
            return res;
        }
        #endregion

        #region Завдання 13: Формування повідомлень
        static CurriedTernaryStringOp FormatMessageCurried() => prefix => suffix => text => $"{prefix}{text}{suffix}";
        #endregion

        #region Завдання 14: Functional Pricing Engine
        static double AddTax(double price, double tax) => price * (1 + tax);
        static double ApplyDiscount(double price, double discount) => price * (1 - discount);
        static double ConvertCurrency(double price, double rate) => price * rate;
        static double AddFee(double price, double fee) => price + fee;

        static List<double> MapCustom(UnaryDoubleOp func, List<double> data)
        {
            var res = new List<double>();
            foreach (var item in data) res.Add(func(item));
            return res;
        }
        #endregion
        #region Завдання 17: Власний приклад використання
        static void LogMessage(string level, string module, string message)
        {
            Console.WriteLine($"[{level}] {module}: {message}");
        }
        static UnaryLogOp CreateLogger(TernaryLogOp logger, string fixedLevel, string fixedModule)
        {
            return msg => logger(fixedLevel, fixedModule, msg);
        }
        static CurriedStringOp3 UrlBuilder() => protocol => domain => path => $"{protocol}://{domain}/{path}";

        #endregion

        static void Main(string[] args)
        {
            Console.WriteLine("=== Завдання 1: Звичайні функції ===");
            Console.WriteLine($"Add(2, 3) = {Add(2, 3)}");
            Console.WriteLine($"Multiply(2, 3) = {Multiply(2, 3)}");
            Console.WriteLine($"Power(2, 3) = {Power(2, 3)}\n");

            Console.WriteLine("=== Завдання 3: Карування додавання ===");
            var addCurried = AddCurried();
            Console.WriteLine($"add_curried(2)(3) = {addCurried(2)(3)}");
            var add10 = addCurried(10);
            Console.WriteLine($"add10(7) = {add10(7)}\n");

            Console.WriteLine("=== Завдання 4: Карування множення ===");
            var mulCurried = MultiplyCurried();
            var doubleFunc = mulCurried(2);
            var tripleFunc = mulCurried(3);
            List<double> nums = new List<double> { 1, 2, 3, 4, 5 };
            Console.Write("Подвоєні: ");
            foreach (var n in nums) Console.Write($"{doubleFunc(n)} ");
            Console.Write("\nПотроєні: ");
            foreach (var n in nums) Console.Write($"{tripleFunc(n)} ");
            Console.WriteLine("\n");

            Console.WriteLine("=== Завдання 5: Карування 3 аргументів (Volume) ===");
            var volCurried = VolumeCurried();
            Console.WriteLine($"volume_curried(2)(3)(4) = {volCurried(2)(3)(4)}");
            var boxBase = volCurried(2)(5); 
            Console.WriteLine($"box_base(10) = {boxBase(10)}");
            Console.WriteLine($"box_base(20) = {boxBase(20)}\n");

            Console.WriteLine("=== Завдання 6: Карування рядків ===");
            var msgCurried = MessageCurried();
            var errorMsg = msgCurried("Error");
            var warningMsg = msgCurried("Warning");
            var infoMsg = msgCurried("Info");
            Console.WriteLine(errorMsg("File not found"));
            Console.WriteLine(warningMsg("Low memory"));
            Console.WriteLine(infoMsg("Process started\n"));

            Console.WriteLine("=== Завдання 7, 8, 9, 10: Часткове застосування (Partial) ===");
            var add5Partial = PartialAddFirst(Add, 5);
            Console.WriteLine($"partial_add5(3) = {add5Partial(3)}");
            var usdToUah = PartialAddFirst((amt, rate) => amt * rate, 40);
            var eurToUah = PartialAddFirst((amt, rate) => amt * rate, 43);
            Console.WriteLine($"USD to UAH (100): {usdToUah(100)}");
            Console.WriteLine($"EUR to UAH (100): {eurToUah(100)}");
            BinaryStringOp logFunc = (level, msg) => $"[{level}] {msg}";
            var logInfo = PartialStringFirst(logFunc, "INFO");
            var logErr = PartialStringFirst(logFunc, "ERROR");
            Console.WriteLine(logInfo("App started"));
            Console.WriteLine(logErr("Cannot connect to db\n"));

            Console.WriteLine("=== Завдання 11: Power двома способами ===");
            var curriedPower = (CurriedBinaryDoubleOp)(b => exp => Math.Pow(b, exp));
            var squarePartial = PartialAddSecond(Power, 2);
            var cubePartial = PartialAddSecond(Power, 3);
            Console.WriteLine($"Square(5) via Partial: {squarePartial(5)}");
            Console.WriteLine($"Cube(3) via Partial: {cubePartial(3)}\n");

            Console.WriteLine("=== Завдання 12: Validators ===");
            var gtCurried = GreaterThanCurried();
            var gt10 = gtCurried(10);
            var gt100 = gtCurried(100);
            List<double> filterData = new List<double> { 5, 10, 15, 50, 100, 150 };
            Console.WriteLine($" > 10:  {string.Join(", ", FilterCustom(gt10, filterData))}");
            Console.WriteLine($" > 100: {string.Join(", ", FilterCustom(gt100, filterData))}\n");

            Console.WriteLine("=== Завдання 13: Formatting Messages ===");
            var fmtCurried = FormatMessageCurried();
            var htmlBold = fmtCurried("<b>")("</b>");
            var mdBold = fmtCurried("**")("**");
            var bracket = fmtCurried("( ")(" )");
            Console.WriteLine(htmlBold("Python"));
            Console.WriteLine(mdBold("FP"));
            Console.WriteLine(bracket("Currying") + "\n");

            Console.WriteLine("=== Завдання 14: Pricing Engine Pipeline ===");
            List<double> prices = new List<double> { 100, 250, 400, 999 };
            var disc10 = PartialAddSecond(ApplyDiscount, 0.10);
            var tax20 = PartialAddSecond(AddTax, 0.20);
            var fee50 = PartialAddSecond(AddFee, 50);
            var convUsdUah = PartialAddSecond(ConvertCurrency, 40);
            List<double> currentPrices = prices;
            currentPrices = MapCustom(disc10, currentPrices);     // Знижка
            currentPrices = MapCustom(tax20, currentPrices);      // Податок
            currentPrices = MapCustom(fee50, currentPrices);      // Збір
            currentPrices = MapCustom(convUsdUah, currentPrices); // Конвертація

            Console.WriteLine($"Фінальні ціни: {string.Join(", ", currentPrices)}\n");

            Console.WriteLine("========== ЗАВДАННЯ 17: Власний приклад ==========");
            Console.WriteLine("--- Приклад 1: Часткове застосування (Логування) ---");
            UnaryLogOp dbErrorLogger = CreateLogger(LogMessage, "ERROR", "Database");
            UnaryLogOp apiInfoLogger = CreateLogger(LogMessage, "INFO", "API_Controller");
            dbErrorLogger("Connection timeout.");
            apiInfoLogger("User successfully authenticated.");
            apiInfoLogger("Data fetched from cache.\n");

            Console.WriteLine("--- Приклад 2: Карування (URL Builder) ---");
            var urlEngine = UrlBuilder();
            var secureLinkBuilder = urlEngine("https");
            var mySiteBuilder = secureLinkBuilder("mysite.com");
            Console.WriteLine($"Посилання на профіль: {mySiteBuilder("users/profile")}");
            Console.WriteLine($"Посилання на налаштування: {mySiteBuilder("settings")}");

            Console.ReadLine();
        }
    }
}