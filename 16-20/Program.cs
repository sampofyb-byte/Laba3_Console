using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _16_20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Лаба 3";

            // Задание 16
            Console.WriteLine("Задание 16");
            Console.Write("Введите a и b через пробел: ");
            string[] input = Console.ReadLine().Split(' ');
            int a = int.Parse(input[0]);
            int b = int.Parse(input[1]);
            Console.WriteLine($"a является делителем b: {b % a == 0}");
            Console.WriteLine($"b является делителем a: {a % b == 0}");

            // Задание 17
            Console.WriteLine("Задание 17");
            Console.WriteLine("Первый прямоугольник:");
            Console.Write("  x1 левого нижнего угла: ");
            double x1 = double.Parse(Console.ReadLine());
            Console.Write("  y1 левого нижнего угла: ");
            double y1 = double.Parse(Console.ReadLine());
            Console.Write("  ширина: ");
            double w1 = double.Parse(Console.ReadLine());
            Console.Write("  высота: ");
            double h1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Второй прямоугольник:");
            Console.Write("  x2 левого нижнего угла: ");
            double x2 = double.Parse(Console.ReadLine());
            Console.Write("  y2 левого нижнего угла: ");
            double y2 = double.Parse(Console.ReadLine());
            Console.Write("  ширина: ");
            double w2 = double.Parse(Console.ReadLine());
            Console.Write("  высота: ");
            double h2 = double.Parse(Console.ReadLine());

            double r1x2 = x1 + w1, r1y2 = y1 + h1;
            double r2x2 = x2 + w2, r2y2 = y2 + h2;

            bool firstInSecond = x1 >= x2 && y1 >= y2 && r1x2 <= r2x2 && r1y2 <= r2y2;
            bool secondInFirst = x2 >= x1 && y2 >= y1 && r2x2 <= r1x2 && r2y2 <= r1y2;

            Console.WriteLine($"а) Первый принадлежит второму: {firstInSecond}");
            Console.WriteLine($"б) Один принадлежит другому: {firstInSecond || secondInFirst}");

            bool intersect = !(r1x2 <= x2 || r2x2 <= x1 || r1y2 <= y2 || r2y2 <= y1);
            Console.WriteLine($"в) Пересекаются: {intersect}");

            // Задание 18
            Console.WriteLine("Задание 18");
            Console.Write("Введите год: ");
            int year = int.Parse(Console.ReadLine());
            bool isLeap = (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
            Console.WriteLine($"Високосный: {isLeap}");

            // Задание 19
            Console.WriteLine("Задание 19");
            Console.Write("Размеры стола a и b через пробел (a > b): ");
            input = Console.ReadLine().Split(' ');
            int stA = int.Parse(input[0]);
            int stB = int.Parse(input[1]);
            Console.Write("Размеры кости c, d, e через пробел (c > d > e): ");
            input = Console.ReadLine().Split(' ');
            int c = int.Parse(input[0]);
            int d = int.Parse(input[1]);
            int e = int.Parse(input[2]);

            // Кость кладётся гранью c×d на стол
            int count1 = (stA / c) * (stB / d);
            int count2 = (stA / d) * (stB / c);
            int maxCount = Math.Max(count1, count2);
            Console.WriteLine($"Наибольшее количество костей: {maxCount}");

            // Задание 20
            Console.WriteLine("Задание 20");
            Console.Write("Введите k (1-365): ");
            int k = int.Parse(Console.ReadLine());
            int dayOfWeek = k % 7;
            bool isWeekend = dayOfWeek == 6 || dayOfWeek == 0;
            Console.WriteLine($"День недели (1-пн, 7-вс): {(dayOfWeek == 0 ? 7 : dayOfWeek)}");
            Console.WriteLine($"Выходной: {isWeekend}");

            // Дополнение: два числа без полного условного оператора
            Console.Write("Введите два числа через пробел: ");
            input = Console.ReadLine().Split(' ');
            double num1 = double.Parse(input[0]);
            double num2 = double.Parse(input[1]);
            double maxV = num1 > num2 ? num1 : num2;
            double minV = num1 < num2 ? num1 : num2;
            Console.WriteLine($"Наибольшее: {maxV}, Наименьшее: {minV}");

            Console.Write("Нажми любую клавишу...");
            Console.ReadKey();
        }
    }
}
