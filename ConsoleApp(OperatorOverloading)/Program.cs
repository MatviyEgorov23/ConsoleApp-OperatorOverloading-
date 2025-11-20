using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_OperatorOverloading_
{
    class Program
    {
        static void Main(string[] args)
        {
            Spivrobitnyk emp1 = new Spivrobitnyk("Matviy", 15000);
            Spivrobitnyk emp2 = new Spivrobitnyk("Matvei", 18000);

            emp1 = emp1 + 2000;  // підвищення зарплати
            emp2 = emp2 - 1000;  // зниження зарплати

            Console.WriteLine(emp1);
            Console.WriteLine(emp2);

            Console.WriteLine(emp1 > emp2);
            Console.WriteLine(emp1 == emp2);
        }
    }
}
