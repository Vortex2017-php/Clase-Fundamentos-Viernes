using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SE11_C
{
    internal class Ejer4
    {
        static void Main(string[] args)
        {
            int[] num = new int[10];

            for (int i = 0; i < num.Length; i++)
            {
                Console.WriteLine($"Ingrese número {i + 1}: ");
                num[i] = int.Parse( Console.ReadLine() );
            }

            Console.WriteLine("\n\nArreglo Ingresado: ");
            foreach (int i in num)
                Console.WriteLine(i+" ");

            Console.WriteLine("\nLista de Pares: ");
            for (int i = 0; i < num.Length; i++)
            {
                if (num[i] % 2 == 0)
                    Console.WriteLine(num[i] + " ");

            }
        }
    }
}
