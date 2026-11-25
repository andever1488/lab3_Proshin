using System;
using System.Diagnostics;
namespace FirstProgram
{
    class Program
    {
        public class Counters
        {
            const double E = Math.E;
            const double PI = Math.PI;
            static void Main()
            {
                bool isContinue = true;

                while (isContinue)
                {
                    Console.WriteLine("1. Отгадай ответ");
                    Console.WriteLine("2. Об авторе");
                    Console.WriteLine("3. Сортировка массива");
                    Console.WriteLine("4. Выход");
                    int menu;
                    string input;
                    Console.Write("Введите номер пункта меню: ");
                    while (true)
                    {
                        input = Console.ReadLine();
                        if (IsInt(input))
                        {
                            menu = int.Parse(input);
                            break;
                        }
                        Console.Write("Введите корректный номер пункта меню (целое число)!: ");

                    }
                    switch (menu)
                    {
                        case 1:
                            Menu1();
                            break;
                        case 2:
                            Menu2();
                            break;
                        case 3:
                            Menu3();
                            break;
                        case 4:
                            if (Menu4() == true)
                            {
                                isContinue = false;
                            }
                            break;
                        default:
                            Console.WriteLine("Ошибка! Попробуйте ещё раз.");
                            break;
                    }
                }
            }
            static double Calc(double a, double b)
            {
                const double E = Math.E;
                const double PI = Math.PI;
                double res = Math.Pow(Math.Cos(PI), 7);
                res = res + Math.Sqrt(Math.Log(Math.Pow(b, 4), E));
                res = res / Math.Sin(Math.Pow(PI / 2.0 + a, 2));
                res = Math.Round(res, 2);
                return res;
            }
            static bool IsDouble(string x)
            {
                return double.TryParse(x, out _);
            }
            static bool IsInt(string x)
            {
                return int.TryParse(x, out _);
            }
            static bool IsChar(string x)
            {
                return char.TryParse(x, out _);
            }
            static void Menu1()
            {
                string input;
                Console.Write("Введите значение а: ");
                double a;
                while (true)
                {
                    input = Console.ReadLine();
                    if (IsDouble(input))
                    {
                        a = double.Parse(input);
                        if (a != Math.Round((-PI / 2.0), 2))
                        {
                            break;
                        }

                    }

                    Console.Write("Введите корректное значение а (десятичная дробь) не равное п/2!: ");

                }
                Console.Write("Введите значение b: ");
                double b;
                while (true)
                {
                    input = Console.ReadLine();
                    if (IsDouble(input))
                    {
                        b = double.Parse(input);
                        if (b > 0)
                        {
                            break;
                        }
                    }

                    Console.Write("Введите корректное значение b (десятичная дробь) большее 0!: ");

                }

                double res = Calc(a, b);

                static void Guesser(double res)
                {
                    double predict;
                    bool flag = true;
                    int count = 3;
                    string input;
                    while (flag)
                    {

                        Console.Write("Введите ваш предполагаемый ответ: ");
                        while (true)
                        {
                            input = Console.ReadLine();
                            if (IsDouble(input))
                            {
                                predict = double.Parse(input);
                                break;
                            }
                            Console.Write("Ошибка! Введите коректное значение предполагаемого ответа: ");
                        }
                        if (res == predict)
                        {
                            flag = false;
                            Console.WriteLine("Поздравляем! Вы угадали ответ!");
                        }

                        else
                        {
                            if (count == 1)
                            {
                                flag = false;
                            }
                            count -= 1;
                            Console.WriteLine("Не угалали! Осталось попыток: " + count);

                        }
                    }
                    if (count == 0)
                        Console.WriteLine("Вы проиграли! Правильный ответ: " + res);
                }

                Guesser(res);
            }
            
            static void Menu2()
            {
                Console.WriteLine("Прошин Артём Витальевич, 6104-090301D, подгруппа 1");
            }
            static void Menu3()
            {
                static int ArrayLenght()
                {
                    Console.Write("Введите длинну массива: ");
                    string input = Console.ReadLine();
                    while (!IsInt(input) || int.Parse(input) == 0)
                    {
                        Console.Write("Введите корректное значение (ненулевое) длинны массива!: ");
                        input = Console.ReadLine();
                    }
                    int len = int.Parse(input);
                    return len;
                }
                static int[] ArrayMaker(int len)
                {
                    int[] a = new int[len];
                    Random rnd = new Random();
                    for (int i = 0; i < len; i++)
                    {
                        a[i] = rnd.Next(-50, 50);
                    }
                    return a;
                }
                static void ArrayView(int[] a, int len)
                {
                    if (len > 10)
                    {
                        Console.WriteLine("Массив вывести не получится, длина слишком большая");
                    }
                    else
                    {
                        Console.Write("Ваш массив: [ ");
                        for (int i = 0; i < len; i++)
                        {
                            Console.Write(a[i] + " , ");
                        }
                        Console.WriteLine("]");
                    }
                }
                static int[] ArrayCloner(int[] a, int len)
                {
                    int[] ac = new int[len];
                    for (int i = 0; i < len; i++)
                    {
                        ac[i] = a[i];
                    }
                    return ac;
                }
                static int[] BubbleSort(int[] a, int len)
                {
                    for (int i = 0; i < len - 1; i++)
                    {
                        bool swapped = false;
                        for (int j = 0; j < len - 1 - i; j++)
                        {
                            if (a[j] > a[j + 1])
                            {
                                (a[j], a[j + 1]) = (a[j + 1], a[j]);
                                swapped = true;
                            }
                        }
                        if (!swapped)
                        {
                            break;
                        }
                    }
                    return a;
                }
                static int[] ShellSort(int[] a, int len)
                {
                    for (int g = len / 2; g > 0; g /= 2)
                    {
                        for (int i = g; i < len; i++)
                        {
                            int mem = a[i];
                            int j = i;
                            while (j >= g && a[j - g] > mem)
                            {
                                a[j] = a[j - g];
                                j -= g;
                            }
                            a[j] = mem;
                        }
                    }
                    return a;
                }

                Stopwatch sw = new Stopwatch();

                int len = ArrayLenght();
                int[] a = ArrayMaker(len);
                ArrayView(a, len);

                int[] forBubble = ArrayCloner(a, len);
                sw.Start();
                int[] bubbleSorted = BubbleSort(forBubble, len);
                sw.Stop();
                long t1 = sw.ElapsedMilliseconds;
                Console.WriteLine("--- Сортировка пузырьком ---");
                ArrayView(bubbleSorted, len);


                Console.WriteLine("--- Сортировка Шелла ---");
                int[] forShell = ArrayCloner(a, len);
                sw.Restart();
                int[] shellSorted = ShellSort(forShell, len);
                sw.Stop();
                long t2 = sw.ElapsedMilliseconds;
                ArrayView(shellSorted, len);

                if (t1 == 0 && t2 == 0)
                {
                    Console.WriteLine("Сортировка слишком быстрая в обоих случаях, возьмите большую длинну массива для измерений");
                }
                else
                {
                    if (t1 > t2)
                    {
                        Console.WriteLine("Сортировка Шелла быстрее на: " + (t1 - t2) + " милисекунд");
                    }
                    else
                    {
                        Console.WriteLine("Сортировка пузырьком быстрее на: " + (t2 - t1) + " милисекунд");
                    }
                }
                    


            }
            
            static bool Menu4()
            {
                Console.Write("Подтверждаете выход? д/н: ");
                string exit = Console.ReadLine();
                while (!IsChar(exit) || (exit != "д" && exit != "н"))
                {
                    Console.Write("Ошибка! Введите д/н: ");
                    exit = Console.ReadLine();
                }
                switch (exit)
                {
                    case "д":
                        {
                              return true;
                        }
                    case "н": return false;
                }
                return false;
            }
        }








    }
}









