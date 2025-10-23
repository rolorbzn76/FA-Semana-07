using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejemplo_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Diseñe un programa para generar la tabla de multiplicar del 5
            int producto;
            for (int i = 1; i <= 12; i++)
            {
                producto = 5 * i;
                Console.WriteLine($"{i} * 5 = {producto}");
            }
        }
    }
}
