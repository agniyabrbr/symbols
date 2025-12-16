using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace symbols
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char hearts = '\u2665';
            char.IsLetter('H'); //проверяет это буква?
            char.IsDigit('3'); //проверяет это цифра?
            char.ToLower('H');//к нижнему регистру
            char.ToUpper('a');//к верхнему регистру


            string name = "Артем";
            string group = "223";
            string emptystring = " ";
            Console.WriteLine(name + emptystring + group); //контактенация
            Console.WriteLine($"Студент {name} обучается в группе {group}"); //интерполяция строк
            
            int len = group.Length; //длина переменной 
            char firstLetter = name[0]; //с какой буквы начинается переменная

            //поиск подстроки
            string sentence = "Кот сидит на трубе";
            int position = sentence.IndexOf("сидит"); //с какого индекса начинается искомое слово
            bool contains = sentence.Contains("на"); //содержит ли строка такое слово - true/false
            //проверка начала и конца строки
            bool start = sentence.StartsWith("Кот"); //начало
            bool end = sentence.EndsWith("трубе"); //конец

            //изменение регистра
            string mixed = "HeLlO";
            string lower = mixed.ToLower();
            Console.WriteLine(lower); //все буквы маленькие
            Console.WriteLine(mixed.ToUpper()); //все буквы большие

            //удаление лишних пробелов
            string withSpaces = "  text  ";
            Console.WriteLine(withSpaces);
            Console.WriteLine(withSpaces.Trim()); //удаляет лишние пробелы
            Console.WriteLine(withSpaces.TrimStart());//удаляет лишние пробелы в начале строки
            Console.WriteLine(withSpaces.TrimEnd());//удаляет лишние пробелы в конце строки

            //замена слова
            string original = "I love apples";
            string replace = original.Replace("apples", "pears");
            Console.WriteLine(original);
            Console.WriteLine(replace);

            //разделение на подстроки (из массива в строки)
            string goods = "карандаш,ручка,линейка,тетрадь";
            string[] goodsToArray = goods.Split(',');
            /*теперь массив будет хранить:
             * [0] карандаш
             *[1] ручка
             *[2] линейка
             *[3] тетрадь
             */

            //объединение подстрок (из строк в массив)
            string[] words = { "Hello", "223", "group!" };
            string sentence1 = string.Join(" ", words); //" " - клей для элементов массива
            string sentence2 = string.Join(", ", words); //вывод самого массива
            Console.WriteLine(sentence1);
            Console.WriteLine(sentence2);

            StringBuilder sb = new StringBuilder();
            //быстрое добавление
            sb.Append("Привет");
            sb.Append(" ");
            sb.Append("мир!");
            //вставка в определенную позицию (по индексу)
            sb.Insert(6, "дорогой");
            //замена слова в массиве
            sb.Replace("дорогой", " любимый");
            string finalString = sb.ToString(); 
            Console.WriteLine(finalString);     






        }
       
    }
}
