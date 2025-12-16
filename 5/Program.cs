using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите слово на проверку палиндром ли оно:");
            string a = Console.ReadLine();
            string b = a.ToLower();
            int len = b.Length;
            bool palindrome = true;
            //проверка символов от начала и конца к центру
            for (int i = 0; i < len / 2; i++)
            {
                if (b[i] != b[len - i - 1])
                {
                    palindrome = false;
                    break;
                }
            }
            
            if (palindrome)
            {
                Console.WriteLine($"Слово \"{a}\" является палиндромом.");
            }
            else
            {
                Console.WriteLine($"Слово \"{a}\" не является палиндромом.");
            }

        }
    }
}
