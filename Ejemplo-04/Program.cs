using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejemplo_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Diseñe un programa que imprima y sume la siguiente serie:
            // 3, 10, 17, 24, 31, ..., 94

            // Los acumuladores o contadores se deben inicializar en 0
            int suma = 0;   // suma es un ACUMULADOR
            int can = 0;   // can es un CONTADOR
            
            for (int i = 3; i <= 94; i += 7)
            {
                Console.WriteLine(i);
                suma += i;  // suma = suma + i
                can++;
            }
            Console.WriteLine($"Suma: {suma}");
            Console.WriteLine($"Cantidad: {can}");
        }
    }
}
