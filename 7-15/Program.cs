using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7_15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Лаба 3";

            // Задание 7
            Console.WriteLine("Задание 7");
            Console.Write("Введите x: ");
            double x = double.Parse(Console.ReadLine());
            double y = x > 0 ? Math.Sin(x) : Math.Cos(x);
            Console.WriteLine($"y = {y}");

            // Задание 8-9
            Console.WriteLine("Задания 8-9");
            Console.Write("Введите два числа через пробел: ");
            string[] input = Console.ReadLine().Split(' ');
            double a = double.Parse(input[0]);
            double b = double.Parse(input[1]);
            Console.WriteLine($"Большее: {Math.Max(a, b)}");
            Console.WriteLine($"Меньшее: {Math.Min(a, b)}");

            // Задание 10
            Console.WriteLine("Задание 10");
            Console.Write("Введите три числа через пробел: ");
            input = Console.ReadLine().Split(' ');
            double n1 = double.Parse(input[0]);
            double n2 = double.Parse(input[1]);
            double n3 = double.Parse(input[2]);
            double max3 = n1 > n2 ? (n1 > n3 ? n1 : n3) : (n2 > n3 ? n2 : n3);
            double min3 = n1 < n2 ? (n1 < n3 ? n1 : n3) : (n2 < n3 ? n2 : n3);
            Console.WriteLine($"Наибольшее: {max3}");
            Console.WriteLine($"Наименьшее: {min3}");

            // Задание 11
            Console.WriteLine("Задание 11");
            Console.Write("Введите четыре числа через пробел: ");
            input = Console.ReadLine().Split(' ');
            double m1 = double.Parse(input[0]);
            double m2 = double.Parse(input[1]);
            double m3 = double.Parse(input[2]);
            double m4 = double.Parse(input[3]);
            double max4 = m1;
            if (m2 > max4) max4 = m2;
            if (m3 > max4) max4 = m3;
            if (m4 > max4) max4 = m4;
            double min4 = m1;
            if (m2 < min4) min4 = m2;
            if (m3 < min4) min4 = m3;
            if (m4 < min4) min4 = m4;
            Console.WriteLine($"Наибольшее: {max4}");
            Console.WriteLine($"Наименьшее: {min4}");

            // Задание 12
            Console.WriteLine("Задание 12");
            Console.Write("Расстояние в км: ");
            double km = double.Parse(Console.ReadLine());
            Console.Write("Расстояние в футах: ");
            double ft = double.Parse(Console.ReadLine());
            double ftToKm = ft * 0.305 / 1000.0;
            if (km < ftToKm)
                Console.WriteLine("Расстояние в км меньше");
            else if (ftToKm < km)
                Console.WriteLine("Расстояние в футах меньше");
            else
                Console.WriteLine("Расстояния равны");

            // Задание 13
            Console.WriteLine("Задание 13");
            Console.Write("Скорость в км/ч: ");
            double kmh = double.Parse(Console.ReadLine());
            Console.Write("Скорость в м/с: ");
            double ms = double.Parse(Console.ReadLine());
            double msToKmh = ms * 3.6;
            if (kmh > msToKmh)
                Console.WriteLine("Скорость в км/ч больше");
            else if (msToKmh > kmh)
                Console.WriteLine("Скорость в м/с больше");
            else
                Console.WriteLine("Скорости равны");

            // Задание 14
            Console.WriteLine("Задание 14");
            Console.Write("Введите натуральное число: ");
            int num = int.Parse(Console.ReadLine());
            int lastDigit = num % 10;
            Console.WriteLine($"а) Оканчивается чётной цифрой: {lastDigit % 2 == 0}");
            Console.WriteLine($"б) Оканчивается нечётной цифрой: {lastDigit % 2 != 0}");

            // Задание 15
            Console.WriteLine("Задание 15");
            Console.Write("Радиус круга: ");
            double R = double.Parse(Console.ReadLine());
            Console.Write("Сторона квадрата: ");
            double side = double.Parse(Console.ReadLine());
            double circleArea = Math.PI * R * R;
            double squareArea = side * side;
            if (circleArea > squareArea)
                Console.WriteLine("Площадь круга больше");
            else if (squareArea > circleArea)
                Console.WriteLine("Площадь квадрата больше");
            else
                Console.WriteLine("Площади равны");

            Console.Write("Нажми любую клавишу...");
            Console.ReadKey();
        }
    }
}
