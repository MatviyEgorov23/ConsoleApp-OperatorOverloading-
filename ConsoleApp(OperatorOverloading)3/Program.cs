using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_OperatorOverloading_3
{
    class Program
    {
        static void Main(string[] args)
        {
            CreditCard card1 = new CreditCard("1234 5678 9999 0000", 123, 1500);
            CreditCard card2 = new CreditCard("4444 2222 1111 0000", 777, 2000);

            card1 = card1 + 300;   // Поповнення
            card2 = card2 - 500;   // Списання

            Console.WriteLine(card1);
            Console.WriteLine(card2);

            Console.WriteLine(card1 == card2); // порівняння CVC
            Console.WriteLine(card1 > card2);  // порівняння балансу
        }
    }
}
