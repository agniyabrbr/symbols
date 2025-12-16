using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string email = "user.example@gmail.com";
            bool dog = email.Contains("@");
            if (dog == true)
            {
                int a = email.IndexOf("@");
                string user = email.Substring(0, a);
                string hideUser = new string ('*', user.Length);
                string afterdog = email.Substring(a);
                Console.WriteLine($"почта пользователя: {email}");
                Console.WriteLine($"замаскированная почта пользователя: {hideUser}{afterdog}");
            } 
            else
            {
                Console.WriteLine("почта не содержит домен @");
            }
        }
    }
}
