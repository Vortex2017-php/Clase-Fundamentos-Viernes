using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SE11_C
{
    internal class ejer3
    {
        static void Main(string[] args)
        {
            int[] num = { 10, 50, 6, 3, 7, 20};

            Console.WriteLine("Arreglo ");
            foreach (int i in num)
                Console.WriteLine(i + " ");

            int minimo = num[0];
            int maximo = num[0];

            for (int i = 0; i < num.Length; i++)
            {
                if (num[i] < minimo)
                    minimo = num[i];
                if  (num[i] > maximo)  
                    maximo = num[i];
            }

            Console.WriteLine("\nMinimo: " + minimo);
            Console.WriteLine("\nMaximo: " + maximo);
        }
    }
}
