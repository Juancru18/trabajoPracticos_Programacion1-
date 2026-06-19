using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] notas = new double[5];
            int aprobados = 0;
            double nota, suma, promedio, notaAlta, notaBaja;

            suma = 0;

            Console.WriteLine("----- SISTEMA DE GESTION DE NOTAS -----");
            Console.WriteLine("Ingrese las 5 notas del alumno");
            Console.WriteLine("");

            for (int i = 0; i < notas.Length; i++)
            {
                Console.WriteLine($"--- Nota {i + 1} ---");
                Console.WriteLine("Ingrese la nota:");
                nota = double.Parse(Console.ReadLine());
                notas[i] = nota;

                suma = (suma + nota);

                if (nota >= 6)
                {
                    aprobados++;
                }

            }

            Console.WriteLine("----- RESUMEN DE NOTAS -----");

            promedio = (suma / notas.Length);
            Console.WriteLine($"Promedio de notas: {promedio}");

            notaAlta = ObtenerNotaAlta(notas);
            Console.WriteLine($"Nota mas alta: {notaAlta}");

            notaBaja = ObtenerNotaBaja(notas);
            Console.WriteLine($"Nota mas baja: {notaBaja}");

            Console.WriteLine($"Cantidad de aprobados: {aprobados}");


        }

        public static double ObtenerNotaAlta(double[] notas)
        {
            double mayor = notas[0];

            for (int i = 1; i < notas.Length; i++)
            {
                 if (notas[i] > mayor)
                 {
                    mayor = notas[i];
                 }
            }
            return mayor;
        }

       public static double ObtenerNotaBaja(double[] notas)
       {
            double menor = notas[0];

            for (int i = 1; i < notas.Length; i++)
            {
                if (notas[i] < menor)
                {
                    menor = notas[i];
                }
            }
            return menor;
       }
    }
}

