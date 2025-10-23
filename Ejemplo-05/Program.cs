using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejemplo_05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             * Desarrolle un programa que muestre y sume 12 fracciones según se muestra:
                4/3
                8/5
                12/7
                16/9
                .
                .
                .
            */
            int num = 4, den = 3;
            double suma = 0;
            for (int i = 1; i <= 12; i++)
            {
                Console.WriteLine($"{num}/{den}");
                suma += 1.0 * num / den;
                num += 4;
                den += 2;
            }
            Console.WriteLine($"Suma: {suma}");

        }
    }
}
