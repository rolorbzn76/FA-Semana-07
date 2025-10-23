using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejemplo_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Diseñe un programa para generar la tabla de multiplicar,
            // según el número entero ingresado por el usuario
            int producto, factor;

            Console.Write("Ingrese el factor: ");
            factor = int.Parse(Console.ReadLine());

            for (int i = 1; i <= 12; i++)
            {
                producto = factor * i;
                Console.WriteLine($"{i} * {factor} = {producto}");
            }
        }
    }
}
