using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO02
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese su saldo actual: ");
            decimal saldo = decimal.Parse(Console.ReadLine());

            if (saldo > 0)
            {
                Console.WriteLine("Su cuenta esta en estado positivo.");
            }

            else
            {
                Console.WriteLine("Su cuenta esta sobregirada. por favor regularice sun deuda");
            }
        }
    }
}
