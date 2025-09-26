using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NaturalichIbarra_T1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int suma = 0; //se declara la variable

            for (int i = 100; i <= 200; i+=2) // (bucle) 
            {
                {
                    if (i < 150 || i > 176) // Excluye el rango entre 150 y 176 (inclusive)
                    {
                        suma += i;
                    }
                }
            }

            Console.WriteLine("La suma de los números pares entre 100 y 200, excluyendo el rango 150-176, es: " + suma);
            Console.ReadKey();
        }
    }
}

