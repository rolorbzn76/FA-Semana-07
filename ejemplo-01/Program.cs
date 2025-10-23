using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejemplo_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Estructura repetitiva que muestra los 10 primeros enteros
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine();

            // Mostrar los primeros 15 números pares: 2, 4, 6, 8... 30
            for (int i = 2; i <= 30; i += 2)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine();

            // Mostrar los números impares desde 21 hasta 1
            for (int i = 21; i >= 1; i -= 2)
            {
                Console.WriteLine(i);
            }
        }
    }
}
