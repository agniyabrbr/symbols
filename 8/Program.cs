using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string fruits = "яблоко, банан , апельсин,киви, груша";

            //разделение строки на массив
            string[] fruitsArray = fruits.Split(',');

            //лишние пробелы
            for (int i = 0; i < fruitsArray.Length; i++)
            {
                fruitsArray[i] = fruitsArray[i].Trim();
            }
            
            Array.Sort(fruitsArray);

            //обратно из массива в строку
            string result = string.Join("; ", fruitsArray);
            Console.WriteLine($"начальная строка: {fruits}");
            Console.WriteLine($"исправленная строка: {result}");
        }
    }
}
