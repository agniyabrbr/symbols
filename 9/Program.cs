using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите слово на английском языке (строчные буквы): ");
            string word = Console.ReadLine();

            StringBuilder shifr = new StringBuilder();
            string alphabet = "abcdefghijklmnopqrstuvwxyz";

            foreach (char letter in word)
            {
                //какая позиция буквы в алфавите
                int position = alphabet.IndexOf(letter);

                if (position != -1) //если буква есть в алфавите
                {
                    //+3 (новая позиция)
                    int newPosition = (position + 3) % 26;
                    //получаем новую букву
                    char newLetter = alphabet[newPosition];
                    shifr.Append(newLetter);
                }
                else
                {
                    //если символ - не англ буква, то оставляем как есть
                    shifr.Append(letter);
                }
            }

            Console.WriteLine($"Исходное слово: {word}");
            Console.WriteLine($"Зашифрованное слово: {shifr}");
        }
    }
}
