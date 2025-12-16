using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            StringBuilder passwordgen = new StringBuilder();
            string alfavit = "abcdefghijklmnopqrstuvwxyz";
            string numbers = "0123456789";
            string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            char[] password = new char[8];

            //3 строчные буквы
            for (int i = 0; i < 3; i++)
            {
                int index = random.Next(alfavit.Length);
                password[i] = alfavit[index];
            }

            //3 цифры
            for (int i = 3; i < 6; i++)
            {
                int index = random.Next(numbers.Length);
                password[i] = numbers[index];
            }

            //2 заглавные буквы
            for (int i = 6; i < 8; i++)
            {
                int index = random.Next(Alphabet.Length);
                password[i] = Alphabet[index];
            }

            //перемешивание символов
            for (int i = password.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                char a = password[i];
                password[i] = password[j];
                password[j] = a;
            }

            foreach (char c in password)
            {
                passwordgen.Append(c);
            }

            Console.WriteLine("Сгенерированный пароль: " + passwordgen.ToString());
        }
    }
}
