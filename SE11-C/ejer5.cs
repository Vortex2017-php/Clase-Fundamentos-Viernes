using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SE11_C
{
    internal class ejer5
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese la cantidad de números a ingresar: \n");
            int cant = int.Parse(Console.ReadLine());

            int[] num = new int[cant];
            int suma = 0;
            Console.WriteLine();

            for (int i = 0; i < num.Length; i++)
            {
                Console.Write($"Ingrese número {i + 1}: \n");
                num[i] = int.Parse(Console.ReadLine());
                suma += num[i];
            }
            Console.Write("\n\nLista de números: \n");
            foreach (int i in num)
                Console.Write(i + " ");

            Console.WriteLine("\nSuma total: "+suma);
        }
    }
}
