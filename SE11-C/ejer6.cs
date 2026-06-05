using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SE11_C
{
    internal class ejer6
    {
        static void Main(string[] args)
        {
            string[] nom = new string[5];
            string evaluar;
            int registrados = 0;
            bool duplicado = false;

            for (int i = 0; registrados < nom.Length; i++)
            {
                Console.Write($"Ingrese nombre del producto {registrados + 1}: ");
                evaluar = Console.ReadLine();

                for (int j = 0; j < registrados; j++)
                {
                    if (nom[j] == evaluar)
                    {
                        Console.WriteLine("Producto duplicado. Intente nuevamente.");
                        duplicado = true;
                        break;
                    }
                }
                if (!duplicado)
                {
                    nom[registrados] = evaluar;
                    registrados++;
                }
            }

            Console.WriteLine("\nLista de productos: ");
            foreach (string s in nom)
                Console.WriteLine(s); 
        }
    }
}