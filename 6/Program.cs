using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace _6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StringBuilder sb = new StringBuilder();
            for (int i=0; i<=10; i++)
            {
                sb.Append(i);
                sb.Append(",");
            }
            sb.Remove(sb.Length - 1, 1); 
            sb.Insert(0, "Числа: ");
            sb.Append(".");
            string final = sb.ToString();
            Console.WriteLine(final);
        }
    }
}
