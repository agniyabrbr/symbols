using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string text = "C# - это современный язык программирования.";
            Console.WriteLine(text);
            int length = text.Length;
            Console.WriteLine($"количество символов в строке: {length}");
            string [] words = text.Split(' ');
            int slova = words.Length;
            Console.WriteLine($"количество слов в тексте: {slova}");
            int position = text.IndexOf("язык");
            Console.WriteLine($"индекс слова \"язык\" в тексте:{position}");
            bool start = text.StartsWith("C#");
            Console.WriteLine($"строка начинается с \"С#\"? - {start}");


        }
    }
}
