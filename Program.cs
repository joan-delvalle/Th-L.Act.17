using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Th_L.Act._17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int count = 8;
                int[] numbers = new int[count];

                Console.WriteLine("Number Classification and Conversion");

                for (int i = 0; i < count; i++)
                {
                    Console.Write($"Enter whole number #{i + 1}: ");
                    while (!int.TryParse(Console.ReadLine(), out numbers[i]) || numbers[i] < 0)
                    {
                        Console.Write("Invalid input. Please enter a non-negative whole number: ");
                    }
                }

                Console.WriteLine("\n Results:");
                for (int i = 0; i < count; i++)
                {
                    int num = numbers[i];
                    string binary = Convert.ToString(num, 2);
                    string evenOdd = (num % 2 == 0) ? "Even" : "Odd";
                    bool isPrime = IsPrime(num);

                    Console.WriteLine($"\nNumber #{i + 1}: {num}");
                    Console.WriteLine($" - Prime Status: {(isPrime ? "Prime" : "Not Prime")}");
                    Console.WriteLine($" - Binary: {binary}");
                    Console.WriteLine($" - Even/Odd: {evenOdd}");
                }
            }

            static bool IsPrime(int number)
            {
                if (number <= 1) return false;
                if (number == 2) return true;
                if (number % 2 == 0) return false;

                for (int i = 3; i <= Math.Sqrt(number); i += 2)
                {
                    if (number % i == 0)
                        return false;
                }

                return true;
            }
        

    }
}

