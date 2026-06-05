using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SE11_C
{
    internal class ejer2
    {
        static void Main(string[] args)
        {
            int[] num = { -2, 5, -1, 0, 8, -6, 3 };

            Console.WriteLine("Arreglo Original");
            foreach (int i in num)
                Console.WriteLine(i+" ");

            Console.WriteLine("\n\nArreglo Reemplazado con 0");

            for (int i = 0; i < num.Length; i++)
            {
                if (num[i] < 0)
                    num[i] = 0;
                Console.WriteLine(num[i] +" ");
            }
        }
    }
}
