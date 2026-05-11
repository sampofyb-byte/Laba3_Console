using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _21_27
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Лаба 3";

            // Задание 21
            Console.WriteLine("Задание 21");
            Console.Write("Введите t (минуты): ");
            double t = double.Parse(Console.ReadLine());
            int cycle = (int)t % 5;
            if (cycle < 3)
                Console.WriteLine("Зелёный");
            else
                Console.WriteLine("Красный");

            // Задание 22
            Console.WriteLine("Задание 22");
            Console.Write("Размеры стола a и b через пробел (a > b): ");
            string[] input = Console.ReadLine().Split(' ');
            int a = int.Parse(input[0]);
            int b = int.Parse(input[1]);
            Console.Write("Размеры прямоугольника c и d через пробел (c > d): ");
            input = Console.ReadLine().Split(' ');
            int c = int.Parse(input[0]);
            int d = int.Parse(input[1]);

            int alongLong = (a / c) * (b / d);
            int alongShort = (a / d) * (b / c);
            if (alongLong > alongShort)
                Console.WriteLine("Больше при размещении длинной стороной вдоль длинной стороны стола");
            else if (alongShort > alongLong)
                Console.WriteLine("Больше при размещении длинной стороной вдоль короткой стороны стола");
            else
                Console.WriteLine("Одинаково");

            // Задание 23
            Console.WriteLine("Задание 23");
            Console.Write("Введите номер карты k (6-14): ");
            int k = int.Parse(Console.ReadLine());
            string rank;
            switch (k)
            {
                case 6: rank = "Шестёрка"; break;
                case 7: rank = "Семёрка"; break;
                case 8: rank = "Восьмёрка"; break;
                case 9: rank = "Девятка"; break;
                case 10: rank = "Десятка"; break;
                case 11: rank = "Валет"; break;
                case 12: rank = "Дама"; break;
                case 13: rank = "Король"; break;
                case 14: rank = "Туз"; break;
                default: rank = "Неверный номер"; break;
            }
            Console.WriteLine($"Достоинство: {rank}");

            //Задание 24
            Console.WriteLine("\n=== Задание 24 ===");
            Console.Write("Введите номер масти m (1-4): ");
            int m = int.Parse(Console.ReadLine());
            Console.Write("Введите номер карты k (6-14): ");
            k = int.Parse(Console.ReadLine());
            string suit;
            switch (m)
            {
                case 1: suit = "пик"; break;
                case 2: suit = "треф"; break;
                case 3: suit = "бубен"; break;
                case 4: suit = "червей"; break;
                default: suit = "?"; break;
            }
            switch (k)
            {
                case 6: rank = "Шестёрка"; break;
                case 7: rank = "Семёрка"; break;
                case 8: rank = "Восьмёрка"; break;
                case 9: rank = "Девятка"; break;
                case 10: rank = "Десятка"; break;
                case 11: rank = "Валет"; break;
                case 12: rank = "Дама"; break;
                case 13: rank = "Король"; break;
                case 14: rank = "Туз"; break;
                default: rank = "?"; break;
            }
            Console.WriteLine($"{rank} {suit}");

            // Задание 25
            Console.WriteLine("Задание 25");
            Console.Write("Введите k (1-365): ");
            k = int.Parse(Console.ReadLine());
            Console.Write("Введите d (1-пн, ..., 7-вс): ");
            d = int.Parse(Console.ReadLine());
            int day = (k + d - 2) % 7 + 1;
            string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };
            Console.WriteLine($"а) День недели (1 января понедельник): {days[(k - 1) % 7]}");
            Console.WriteLine($"б) День недели (1 января — день {d}): {days[day - 1]}");

            // Задание 26
            Console.WriteLine("Задание 26");
            Console.Write("Введите n (количество месяцев с 1990 года): ");
            int n = int.Parse(Console.ReadLine());
            string[] months = { "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
                              "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };
            int monthIndex = n % 12;
            Console.WriteLine($"Месяц: {months[monthIndex]}");

            // Задание 27
            Console.WriteLine("Задание 27");
            Console.Write("Введите номер месяца m и число n через пробел: ");
            input = Console.ReadLine().Split(' ');
            int month = int.Parse(input[0]);
            int dayNum = int.Parse(input[1]);
            int[] daysInMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

            // Предыдущий день
            int prevDay = dayNum - 1;
            int prevMonth = month;
            if (prevDay == 0)
            {
                prevMonth = month - 1;
                if (prevMonth == 0) prevMonth = 12;
                prevDay = daysInMonth[prevMonth - 1];
            }
            Console.WriteLine($"а) Предыдущий день: {prevDay}.{prevMonth}");

            // Следующий день
            int nextDay = dayNum + 1;
            int nextMonth = month;
            if (nextDay > daysInMonth[month - 1])
            {
                nextDay = 1;
                nextMonth = month + 1;
                if (nextMonth > 12) nextMonth = 1;
            }
            Console.WriteLine($"б) Следующий день: {nextDay}.{nextMonth}");

            Console.Write("Нажми любую клавишу...");
            Console.ReadKey();
        }
    }
}
