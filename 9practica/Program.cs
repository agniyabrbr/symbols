using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9practica
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = "анна";
            string city = "москва";
            string nameUp = char.ToUpper(name[0]) + name.Substring(1).ToLower(); //substring возвращает отсавшуюся часть слова
            string cityUp = city.ToUpper();
            Console.WriteLine($"Привет, {nameUp} из {cityUp}!");

        }
    }
}
