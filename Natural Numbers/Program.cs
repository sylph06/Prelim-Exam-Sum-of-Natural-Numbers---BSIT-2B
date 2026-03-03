using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Natural_Numbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int sum = 0;
            Console.WriteLine("Enter a natural number:");
            String n = Console.ReadLine();
            int num = Convert.ToInt32(n);

            for (int i = 1; i <= num; i++)
            {
                sum += i;
            }
            Console.WriteLine("The sum is: " + sum);
        }
    }
}
