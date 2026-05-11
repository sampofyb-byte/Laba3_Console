using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba3_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Лаба 3";

            // Задание 1
            Console.WriteLine("Задание 1");
            Console.WriteLine("Вычисление логических выражений для A и B");
            Console.Write("Введите значение A (true/false): ");
            bool A = bool.Parse(Console.ReadLine());
            Console.Write("Введите значение B (true/false): ");
            bool B = bool.Parse(Console.ReadLine());

            // а) не (не A и не B) и A
            bool C1a = !(!A && !B) && A;
            Console.WriteLine($"а) не (не A и не B) и A = {C1a}");

            // б) не (не A или не B) или A
            bool C1b = !(!A || !B) || A;
            Console.WriteLine($"б) не (не A или не B) или A = {C1b}");

            // в) не (не A или не B) и B
            bool C1c = !(!A || !B) && B;
            Console.WriteLine($"в) не (не A или не B) и B = {C1c}");

            // Задание 2
            Console.WriteLine("Задание 2");
            Console.WriteLine("Вычисление логических выражений для A, B и C");
            Console.Write("Введите значение C (true/false): ");
            bool C = bool.Parse(Console.ReadLine());

            // а) не (A или не B и C)
            bool C2a = !(A || !B && C);
            Console.WriteLine($"а) не (A или не B и C) = {C2a}");

            // б) A и не (B и A или не C)
            bool C2b = A && !(B && A || !C);
            Console.WriteLine($"б) A и не (B и A или не C) = {C2b}");

            // в) не (не A или B и C)
            bool C2c = !(!A || B && C);
            Console.WriteLine($"в) не (не A или B и C) = {C2c}");

            // г) не (A или не B и C) или C
            bool C2d = !(A || !B && C) || C;
            Console.WriteLine($"г) не (A или не B и C) или C = {C2d}");

            // д) не (A и не B или C) и B
            bool C2e = !(A && !B || C) && B;
            Console.WriteLine($"д) не (A и не B или C) и B = {C2e}");

            // е) не (не A или B и C) или A
            bool C2f = !(!A || B && C) || A;
            Console.WriteLine($"е) не (не A или B и C) или A = {C2f}");

            // Задание 3
            Console.WriteLine("Задание 3");
            Console.WriteLine("Вычисление логических выражений для X и Y");
            Console.Write("Введите значение X (true/false): ");
            bool X = bool.Parse(Console.ReadLine());
            Console.Write("Введите значение Y (true/false): ");
            bool Y = bool.Parse(Console.ReadLine());

            // а) (x ∨ y) → (y ≡ x)
            bool C3a = Implication(X || Y, Y == X);
            Console.WriteLine($"а) (x ∨ y) → (y ≡ x) = {C3a}");

            // б) (x ∨ y) ≡ (y ∧ x)
            bool C3b = (X || Y) == (Y && X);
            Console.WriteLine($"б) (x ∨ y) ≡ (y ∧ x) = {C3b}");

            // в) (x ∧ y) ∨ (y → x)
            bool C3c = (X && Y) || Implication(Y, X);
            Console.WriteLine($"в) (x ∧ y) ∨ (y → x) = {C3c}");

            // г) (x ≡ y) → y
            bool C3d = Implication(X == Y, Y);
            Console.WriteLine($"г) (x ≡ y) → y = {C3d}");

            // д) (x ∨ y) → (z ≡ x)
            Console.Write("Введите значение Z (true/false): ");
            bool Z = bool.Parse(Console.ReadLine());
            bool C3e = Implication(X || Y, Z == X);
            Console.WriteLine($"д) (x ∨ y) → (z ≡ x) = {C3e}");

            // е) (x ≡ (z ∨ y)) ∨ ((x → z) ∧ (y → x))
            bool C3f = (X == (Z || Y)) || (Implication(X, Z) && Implication(Y, X));
            Console.WriteLine($"е) (x ≡ (z ∨ y)) ∨ ((x → z) ∧ (y → x)) = {C3f}");

            // ж) y → (z ≡ x)
            bool C3g = Implication(Y, Z == X);
            Console.WriteLine($"ж) y → (z ≡ x) = {C3g}");

            // з) x ≡ (y → z)
            bool C3h = X == Implication(Y, Z);
            Console.WriteLine($"з) x ≡ (y → z) = {C3h}");

            Console.Write("\nНажми любую клавишу...");
            Console.ReadKey();
        }

        // Функция импликации: a → b = !a || b
        static bool Implication(bool a, bool b)
        {
            return !a || b;
        }
    }
}
