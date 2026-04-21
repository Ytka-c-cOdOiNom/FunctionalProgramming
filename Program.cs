namespace FunctionalProgrammingTasks
{
    public class ListNode
    {
        public int val;
        public ListNode next;
        public ListNode(int val = 0, ListNode next = null)
        {
            this.val = val;
            this.next = next;
        }
    }

    public static class RecursionTasks
    {
        #region Завдання 1: Реверс строки
        public static string ReverseStringHead(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return ReverseStringHead(s.Substring(1)) + s[0];
        }
        public static string ReverseStringTail(string s, string acc = "")
        {
            if (string.IsNullOrEmpty(s)) return acc;
            return ReverseStringTail(s.Substring(1), s[0] + acc);
        }
        #endregion

        #region Завдання 2: Зміна місцями сусідніх вузлів
        public static ListNode SwapPairsHead(ListNode head)
        {
            if (head != null && (head.val < 0 || head.val > 100))
                throw new ArgumentOutOfRangeException(nameof(head.val), "Вузол повинен бути між 0 та 100");

            if (head == null || head.next == null) return head;

            ListNode nextNode = head.next;
            head.next = SwapPairsHead(nextNode.next);
            nextNode.next = head;

            return nextNode;
        }

        public static ListNode SwapPairsTail(ListNode head)
        {
            if (head == null || head.next == null) return head;
            ListNode newHead = head.next;
            SwapPairsTailHelper(head, null);
            return newHead;
        }

        private static void SwapPairsTailHelper(ListNode current, ListNode prev)
        {
            if (current != null && (current.val < 0 || current.val > 100))
                throw new ArgumentOutOfRangeException(nameof(current.val), "Вузол повинен бути між 0 та 100");

            if (current == null || current.next == null) return;

            ListNode nextNode = current.next;
            ListNode nextPair = nextNode.next;

            nextNode.next = current;
            current.next = nextPair;

            if (prev != null) prev.next = nextNode;

            SwapPairsTailHelper(nextPair, current);
        }
        #endregion

        #region Завдання 3: Числа Фібоначчі
        public static int FibHead(int n)
        {
            if (n <= 1) return n;
            return FibHead(n - 1) + FibHead(n - 2);
        }
        public static int FibTail(int n, int a = 0, int b = 1)
        {
            if (n == 0) return a;
            if (n == 1) return b;
            return FibTail(n - 1, b, a + b);
        }
        #endregion

        #region Завдання 4: Сходи (Climbing Stairs)
        public static int ClimbStairsHead(int n)
        {
            if (n < 1 || n > 45)
                throw new ArgumentOutOfRangeException(nameof(n), "n = [-1; 45]");

            if (n <= 2) return n;
            return ClimbStairsHeadHelper(n); 
        }

        private static int ClimbStairsHeadHelper(int n)
        {
            if (n <= 2) return n;
            return ClimbStairsHeadHelper(n - 1) + ClimbStairsHeadHelper(n - 2);
        }

        public static int ClimbStairsTail(int n)
        {
            if (n < 1 || n > 45)
                throw new ArgumentOutOfRangeException(nameof(n), "n = [-1; 45]");

            return ClimbStairsTailHelper(n, 1, 2);
        }

        private static int ClimbStairsTailHelper(int n, int a, int b)
        {
            if (n == 1) return a;
            if (n == 2) return b;
            return ClimbStairsTailHelper(n - 1, b, a + b);
        }
        #endregion

        #region Завдання 5: Піднесення до ступеня Pow(x, n)
        private static void ValidatePowInputs(double x, int n)
        {
            if (x <= -100.0 || x >= 100.0)
                throw new ArgumentOutOfRangeException(nameof(x), "x повинно бути між (-100 до 100)");
            if (x == 0 && n <= 0)
                throw new ArgumentException("х не муже бути 0 якщо n <= 0");
        }

        public static double MyPowHead(double x, int n)
        {
            ValidatePowInputs(x, n);
            return MyPowHeadLogic(x, n);
        }

        private static double MyPowHeadLogic(double x, int n)
        {
            if (n == 0) return 1.0;
            if (n < 0) return 1.0 / (x * MyPowHeadLogic(x, -(n + 1)));

            double half = MyPowHeadLogic(x, n / 2);
            if (n % 2 == 0) return half * half;
            else return half * half * x;
        }

        public static double MyPowTail(double x, int n)
        {
            ValidatePowInputs(x, n);
            return PowTailHelper(x, (long)n, 1.0);
        }

        private static double PowTailHelper(double x, long n, double acc)
        {
            if (n == 0) return acc;
            if (n < 0) return PowTailHelper(1.0 / x, -n, acc);

            if (n % 2 == 1)
                return PowTailHelper(x * x, n / 2, acc * x);
            else
                return PowTailHelper(x * x, n / 2, acc);
        }
        #endregion
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Завдання 1: Реверс строки ===");
            string s = "tiger";
            Console.WriteLine($"Вхід: {s}");
            Console.WriteLine($"Головна:  {RecursionTasks.ReverseStringHead(s)}");
            Console.WriteLine($"Хвостова: {RecursionTasks.ReverseStringTail(s)}\n");

            Console.WriteLine("=== Завдання 2: Зв'язаний список ===");
            Action<ListNode> PrintList = (node) => {
                while (node != null) { Console.Write(node.val + " "); node = node.next; }
                Console.WriteLine();
            };

            ListNode head1 = new ListNode(1, new ListNode(2, new ListNode(3, new ListNode(4))));
            Console.Write("Вхід: "); PrintList(head1);
            ListNode res1Head = RecursionTasks.SwapPairsHead(head1);
            Console.Write("Головна:  "); PrintList(res1Head);

            ListNode head2 = new ListNode(1, new ListNode(2, new ListNode(3, new ListNode(4))));
            ListNode res1Tail = RecursionTasks.SwapPairsTail(head2);
            Console.Write("Хвостова: "); PrintList(res1Tail);
            Console.WriteLine();

            Console.WriteLine("=== Завдання 3: Фібоначчі ===");
            int fibN = 4;
            Console.WriteLine($"Вхід: {fibN}");
            Console.WriteLine($"Головна:  {RecursionTasks.FibHead(fibN)}");
            Console.WriteLine($"Хвостова: {RecursionTasks.FibTail(fibN)}\n");

            Console.WriteLine("=== Завдання 4: Сходи ===");
            int stairsN = 4;
            Console.WriteLine($"Вхід: {stairsN}");
            Console.WriteLine($"Головна:  {RecursionTasks.ClimbStairsHead(stairsN)}");
            Console.WriteLine($"Хвостова: {RecursionTasks.ClimbStairsTail(stairsN)}\n");

            Console.WriteLine("=== Завдання 5: Pow(x, n) ===");
            double x1 = 2.00000; int p1 = 10;
            double x2 = 2.10000; int p2 = 3;
            double x3 = 2.00000; int p3 = -2;

            Console.WriteLine($"Вхід: {x1}^{p1}");
            Console.WriteLine($"Головна:  {RecursionTasks.MyPowHead(x1, p1)}");
            Console.WriteLine($"Хвостова: {RecursionTasks.MyPowTail(x1, p1)}");

            Console.WriteLine($"Вхід: {x3}^{p3}");
            Console.WriteLine($"Головна:  {RecursionTasks.MyPowHead(x3, p3)}");
            Console.WriteLine($"Хвостова: {RecursionTasks.MyPowTail(x3, p3)}");

            Console.ReadLine();
        }
    }
}