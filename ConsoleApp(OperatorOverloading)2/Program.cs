using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_OperatorOverloading_2
{
    public class Program
    {
        static void Main(string[] args)
        {
            City c1 = new City("Київ", 3600000);
            City c2 = new City("Львів", 720000);

            c1 = c1 + 10000;  // Приїхали люди
            c2 = c2 - 5000;   // Виїхали люди

            Console.WriteLine(c1);
            Console.WriteLine(c2);

            Console.WriteLine(c1 > c2);
            Console.WriteLine(c1 == c2);
        }
    }
}
