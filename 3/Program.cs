using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string phone = "+79161234567";
            string a = phone.Substring(0,2); //+7
            string b = phone.Substring(2,3); //916
            string c = phone.Substring(5,3); //123
            string d = phone.Substring(8,2); //45
            string e = phone.Substring(10, 2); //67
            Console.WriteLine(phone);
            Console.WriteLine($"{a} ({b}) {c}-{d}-{e}");

        }
    }
}
