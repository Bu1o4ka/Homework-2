using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ThirdLesson
{
    internal class Program
    {
        static string InputStr(string x)
        {
            string Str;
            while (true)
            {
                Console.WriteLine($"Введите {x}: ");
                Str = Console.ReadLine();
                if (Str != "")
                {
                    break;
                } else
                {
                    Console.WriteLine("Не то");
                }
            }
            return Str;
        }
        static int Input(string x)
        {

            int Number;
            while (true)
            {
                Console.WriteLine($"Введите {x}: ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out Number))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Не то");
                }
            }
            return Number;
        }
        static void Task1()
        {
            int x = Input("x");
            
            Console.WriteLine(Abs(x));
        }

        static void Task2()
        {
            int a = Input("a");
            int b = Input("b");
            int c = Input("c");

            Console.WriteLine(Max3(a,b,c));

        }

        static void Task3()
        {
            int count = Input("count");
            string symbol = InputStr("symbol");
            PrintLine(count, symbol);
        }

        static void Task4()
        {
            int times = Input("times");
            string text = InputStr("text");

            Console.WriteLine(Repeat(times, text));
        }

        static void Task5()
        {
            string s = InputStr("s");
            char ch;
            while (true)
            {
                Console.WriteLine($"Введите ch: ");
                string input = Console.ReadLine();
                if (char.TryParse(input, out ch))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Не то");
                }
            }
            int index;
            Console.WriteLine($"{TryIndexOf(s, ch, out index)} {index}");

        }

        static void Task6()
        {
            int value = Input("value");
            int min = Input("min");
            int max = Input("max");

            Console.WriteLine(Clamp(ref value, min, max));
        }

        static void Task7()
        {
            string s = InputStr("s");
            Console.WriteLine(ReverseRec(s));
        }

        static void Task8()
        {
            int n = Input("n");
            n = Abs(n);
            Console.WriteLine(SumDigitsRec(n));
        }

        static void Task9()
        {
            int a = Input("a");
            int b = Input("b");
            int c = Input("c");
            Console.WriteLine(IsTriangle(a, b, c));

        }

        static void Task10()
        {
            int a = Input("a");
            int n = Input("n");
            int fastSteps = 0;
            int recSteps = 0;
            int powFast = PowFast(a,n, ref fastSteps);
            int powRec = PowRec(a,n, ref recSteps);
            Console.WriteLine($"Быстрый: {powFast} {fastSteps}");
            Console.WriteLine($"Обычный: {powRec} {recSteps}");
            Console.WriteLine($"Разница: {recSteps - fastSteps}");
        }

        static void Task11()
        {
            string s = InputStr("s");
            Console.WriteLine(CompressRuns(s));
        }

        static string CompressRuns(string s)
        {
            string Str = "";
            for (int i = 0; i < s.Length - 1; i++)
            {
                if (s[i] != s[i + 1]) {
                    Str += s[i];
                }
            }
            Str += s[s.Length - 1];
            return Str;
        }

        static int PowRec(int a, int n, ref int recSteps)
        {
            recSteps++;
            if (n != 0)
            {
                return a * PowRec(a, n - 1, ref recSteps);
            }
            else
            {
                return 1;
            }
        }

        static int PowFast(int a, int n, ref int fastSteps)
        {
            fastSteps++;
            if (n == 0){
                return 1;
            }
            else if (n % 2 == 0)
            {
                int temp = PowFast(a, n / 2, ref fastSteps);
                return temp * temp;
            }
            else
            {
                return a * PowFast(a, n - 1, ref fastSteps);
            }

        }

        static bool IsTriangle(in int a, in int b, in int c)
        {
            if ((a + b > c)&(a + c > b)&(c + b > a))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        static int SumDigitsRec(int n)
        {
            if (n == 0)
            {
                return 0;
            }
            else
            {
                return (n%10) + SumDigitsRec(n/10);
            }

        }

        static string ReverseRec(string s, int i = 0)
        {
            if (i == s.Length)
                return "";

            return ReverseRec(s, i + 1) + s[i];
        }

        static int Clamp(ref int value, int min, int max)
        {
            if (min > max)
            {
                int temp = min;
                min = max;
                max = temp;
            }
            if (value < min){
                value = min;
            } else if (value > max)
            {
                value = max;
            }
            return value;
        }

        static bool TryIndexOf(string s, char ch, out int index)
        {
            bool fact = false;
            index = -1;
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == ch)
                {
                    fact = true;
                    index = i;
                    break;
                }
            }
            return fact;
        }

        static string Repeat(int times = 3, string text = "*")
        {
            string Str = "";
            for (int i = 0; i < times; i++)
            {
                Str = Str + text;
            }
            return Str;
        }
        static void PrintLine(int count = 10, string symbol = "*")
        {
            string Str = "";
            for (int i = 0; i < count; i++)
            {
                Str = Str + symbol;
            }
            Console.WriteLine(Str);
        }

        static int Max3(int a, int b, int c)
        {
            int max = a;
            if (max < b)
            {
                max = b;
            }
            if (max < c)
            {
                max = c;
            }
            return max;
        }

        static int Abs(int x)
        {
            if (x >= 0)
            {
                return x;
            }
            else
            {
                return 0 - x;
            }
        }

        static void Main(string[] args)
        {
            while(true)
            {
                int TaskNumber2;
                while (true)
                {
                    Console.WriteLine("Введите номер задания (0 - для завершения): ");
                    string TaskNumber = Console.ReadLine();
                    if (int.TryParse(TaskNumber, out TaskNumber2) & (0 <= TaskNumber2) & (TaskNumber2 <= 11))
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Не то");
                    }
                }
                if (TaskNumber2 == 0)
                {
                    break;
                }
                else if (TaskNumber2 == 1)
                {
                    Task1();
                }
                else if (TaskNumber2 == 2)
                {
                    Task2();
                }
                else if (TaskNumber2 == 3)
                {
                    Task3();
                }
                else if (TaskNumber2 == 4)
                {
                    Task4();
                }
                else if (TaskNumber2 == 5)
                {
                    Task5();
                }
                else if (TaskNumber2 == 6)
                {
                    Task6();
                }
                else if (TaskNumber2 == 7)
                {
                    Task7();
                }
                else if (TaskNumber2 == 8)
                {
                    Task8();
                }
                else if (TaskNumber2 == 9)
                {
                    Task9();
                }
                else if (TaskNumber2 == 10)
                {
                    Task10();
                }
                else if (TaskNumber2 == 11)
                {
                    Task11();
                }
            }
            
        }
    }
}
