using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;
            int cantLibros = 0;

            string tituloLibro;
            string buscarLibro;

            string[] libros = new string[100];

            bool encontrado;

            do
            {
                Console.WriteLine("----- SISTEMA DE BIBLIOTECA -----");
                Console.WriteLine("1. Registrar libro");
                Console.WriteLine("2. Buscar libro");
                Console.WriteLine("3. Mostrar catálogo");
                Console.WriteLine("4. Contar libros");
                Console.WriteLine("5. Salir");
                Console.WriteLine("");

                while (!int.TryParse(Console.ReadLine(), out opcion) || opcion < 1 || opcion > 5)
                {
                    Console.WriteLine("Error: opción inválida");
                }

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("--- Registrar libro ---");

                        Console.Write("Ingrese título del libro: ");
                        tituloLibro = Console.ReadLine();

                        libros[cantLibros] = tituloLibro;
                        cantLibros++;

                        Console.WriteLine("Libro registrado");
                        break;

                    case 2:
                        Console.WriteLine("--- Buscar libro ---");

                        if (cantLibros == 0)
                        {
                            Console.WriteLine("No hay libros registrados");
                            break;
                        }

                        Console.Write("Ingrese título a buscar: ");
                        buscarLibro = Console.ReadLine();

                        encontrado = false;

                        for (int i = 0; i < cantLibros; i++)
                        {
                            if (string.Equals(libros[i], buscarLibro, StringComparison.OrdinalIgnoreCase))
                            {
                                Console.WriteLine($"Libro encontrado: {libros[i]}");
                                encontrado = true;
                                break;
                            }
                        }

                        if (!encontrado)
                        {
                            Console.WriteLine("Libro no encontrado");
                        }

                        Console.WriteLine();
                        break;

                    case 3:
                        Console.WriteLine("--- Catálogo de libros ---");

                        if (cantLibros == 0)
                        {
                            Console.WriteLine("No hay libros registrados");
                        }
                        else
                        {
                            for (int i = 0; i < cantLibros; i++)
                            {
                                Console.WriteLine($"{i + 1}. {libros[i]}");
                            }

                            Console.WriteLine();
                        }
                        break;

                    case 4:
                        Console.WriteLine("--- Cantidad de libros ---");
                        Console.WriteLine($"Total de libros registrados: {cantLibros}");
                        break;

                    case 5:
                        Console.WriteLine("Saliendo");
                        break;
                }

            } while (opcion != 5);
        }
    }
}
