using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion, cantContactos = 0;
            string nombreContacto, nombreBuscar;
            string[] nombres = new string[1000];
            bool encontrado;
            bool eliminado;

            do
            {
                Console.WriteLine("----- AGENDA DE CONTACTOS -----");
                Console.WriteLine("Que accion quiere realizar: ");
                Console.WriteLine("1. Agregar contactos.");
                Console.WriteLine("2. Mostrar contactos.");
                Console.WriteLine("3. Buscar por nombre.");
                Console.WriteLine("4. Eliminar contacto.");
                Console.WriteLine("5. Salir de la agenda.");
                Console.WriteLine("");

                while (!int.TryParse(Console.ReadLine(), out opcion) || opcion <= 0 || opcion > 5)
                {
                    Console.WriteLine("Error: El valor ingresado es invalido");
                    Console.WriteLine("");
                }

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("");
                        Console.WriteLine("--- Agregar contacto ---");
                        Console.WriteLine("Ingrese el nombre del contacto: ");
                        nombreContacto = Console.ReadLine();

                        nombres[cantContactos] = nombreContacto;
                        cantContactos++;
                        break;

                    case 2:
                        Console.WriteLine("");
                        Console.WriteLine("--- Mostrar contacto ---");

                        if (cantContactos <= 0)
                        {
                            Console.WriteLine("Todavia no hay contactos");
                            Console.WriteLine("");
                        }
                        else
                        {
                            Console.WriteLine("Lista de contactos: ");

                            Console.WriteLine("N° | Nombre");
                            for (int i = 0; i < cantContactos; i++)
                            {
                                Console.WriteLine($"{i + 1} - {nombres[i]}");
                            }

                            Console.WriteLine("");
                        }
                        break;

                    case 3:
                        Console.WriteLine("");
                        Console.WriteLine("--- Buscar contacto ---");
                        if (cantContactos <= 0)
                        {
                            Console.WriteLine("Todavia no hay contactos");
                        }
                        else
                        {
                            Console.WriteLine("Ingresar nombre: ");
                            nombreBuscar = Console.ReadLine();

                            encontrado = false;

                            for (int i = 0; i < cantContactos; i++)
                            {
                                if (nombres[i].ToLower() == nombreBuscar.ToLower())
                                {
                                    Console.WriteLine($"Contacto encontrado: {nombres[i]}");
                                    encontrado = true;
                                    break;
                                }
                            }

                            if (!encontrado)
                            {
                                Console.WriteLine("Contacto no encontrado");
                            }

                            Console.WriteLine("");
                            break;

                        }
                        Console.WriteLine("");
                        break;

                    case 4:
                        Console.WriteLine("");
                        Console.WriteLine("--- Buscar contacto ---");
                        if (cantContactos <= 0)
                        {
                            Console.WriteLine("Todavia no hay contactos");
                        }
                        else
                        {
                            Console.WriteLine("Ingresar nombre: ");
                            nombreBuscar = Console.ReadLine();

                            eliminado = false;

                            for (int i = 0; i < cantContactos; i++)
                            {
                                if (nombres[i].ToLower() == nombreBuscar.ToLower())
                                {
                                    for (int j = i; j < cantContactos - 1; j++)
                                    {
                                        nombres[j] = nombres[j + 1];
                                    }

                                    cantContactos--;
                                    eliminado = true;

                                    Console.WriteLine($"Contacto ´´{nombreBuscar}´´ eliminado");
                                    break;
                                }
                            }

                            if (!eliminado)
                            {
                                Console.WriteLine("Contacto no encontrado");
                            }

                            Console.WriteLine("");
                        }
                        Console.WriteLine("");
                        break;

                    case 5:
                        Console.WriteLine("");
                        Console.WriteLine("Saliendo");
                        Console.WriteLine("");
                        break;
                            
                    default:
                        Console.WriteLine("Opcion invalida");
                        break;
                }
            }
            while (opcion != 5);

        }
    }
}
