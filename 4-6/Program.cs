using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Лаба 3";

            // Задание 4
            Console.WriteLine("Задание 4");
            Console.Write("Введите число x: ");
            double x = double.Parse(Console.ReadLine());
            Console.Write("Введите число y: ");
            double y = double.Parse(Console.ReadLine());

            // а) x < 2 и y < 3
            bool z4a = x < 2 && y < 3;
            Console.WriteLine($"а) x < 2 и y < 3 = {z4a}");

            // б) неверно, что x < 2
            bool z4b = !(x < 2);
            Console.WriteLine($"б) неверно, что x < 2 = {z4b}");

            // в) x < 1 или y < 2
            bool z4c = x < 1 || y < 2;
            Console.WriteLine($"в) x < 1 или y < 2 = {z4c}");

            // г) неверно, что (x < 0 и x < 5)
            bool z4d = !(x < 0 && x < 5);
            Console.WriteLine($"г) неверно, что (x < 0 и x < 5) = {z4d}");

            // д) x < 0 и y > 5
            bool z4e = x < 0 && y > 5;
            Console.WriteLine($"д) x < 0 и y > 5 = {z4e}");

            // е) 10 < x < 20
            bool z4f = x > 10 && x < 20;
            Console.WriteLine($"е) 10 < x < 20 = {z4f}");

            // ж) x > 3 или x < 1
            bool z4g = x > 3 || x < 1;
            Console.WriteLine($"ж) x > 3 или x < 1 = {z4g}");

            // з) 0 < y < 4 и x < 5
            bool z4h = y > 0 && y < 4 && x < 5;
            Console.WriteLine($"з) 0 < y < 4 и x < 5 = {z4h}");

            // и) x > 3 и x < 10
            bool z4i = x > 3 && x < 10;
            Console.WriteLine($"и) x > 3 и x < 10 = {z4i}");

            // Задание 5
            Console.WriteLine("Задание 5");
            Console.Write("Введите число A: ");
            double A = double.Parse(Console.ReadLine());
            Console.Write("Введите число B: ");
            double B = double.Parse(Console.ReadLine());
            Console.Write("Введите число C: ");
            double C = double.Parse(Console.ReadLine());

            // а) каждое из чисел A и B больше 100
            Console.WriteLine($"а) каждое из A и B > 100: {A > 100 && B > 100}");

            // б) хотя бы одно из A и B положительное
            Console.WriteLine($"б) хотя бы одно из A и B > 0: {A > 0 || B > 0}");

            // в) каждое из A, B, C кратно трем
            Console.WriteLine($"в) A, B, C кратны 3: {A % 3 == 0 && B % 3 == 0 && C % 3 == 0}");

            // г) только одно из A, B, C меньше 50
            bool g = (A < 50 ? 1 : 0) + (B < 50 ? 1 : 0) + (C < 50 ? 1 : 0) == 1;
            Console.WriteLine($"г) только одно < 50: {g}");

            // д) хотя бы одно из A, B, C отрицательно
            Console.WriteLine($"д) хотя бы одно отрицательное: {A < 0 || B < 0 || C < 0}");

            // Задание 6
            Console.WriteLine("Задание 6");
            Console.Write("Введите целое число: ");
            int N = int.Parse(Console.ReadLine());

            // а) целое N кратно двум или трем
            Console.WriteLine($"а) N кратно 2 или 3: {N % 2 == 0 || N % 3 == 0}");

            // б) целое N не кратно трем и оканчивается нулем
            Console.WriteLine($"б) N не кратно 3 и оканчивается 0: {N % 3 != 0 && N % 10 == 0}");

            Console.Write("Нажми любую клавишу...");
            Console.ReadKey();
        }
    }
}
