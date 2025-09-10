using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO01
{
    class Program
    {
        static void Main(string[] args)
        {
            //Simple
            Console.Write("Ingrese un numero: ");
            int edad = Convert.ToInt32(Console.ReadLine());

            if (edad >= 18)

            {
                Console.WriteLine("Mayor de edad ");

            }
            //Doble:
            Console.Write("Ingrese un numero: ");
            int numero = Convert.ToInt32(Console.ReadLine());
            if (numero % 2 == 0)
            {
                Console.WriteLine("El numero es par: ");

            }
            else
            {
                Console.WriteLine("El numero es impar: ");

            }
            Console.ReadKey();


        }
}   }
