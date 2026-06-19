using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            decimal saldo, montoDeposito, montoRetiro;
            int opcion;

            saldo = 1000;

            Console.Write("Ingresando");
            System.Threading.Thread.Sleep(1000);
            Console.Write(".");
            System.Threading.Thread.Sleep(1000);
            Console.Write(".");
            System.Threading.Thread.Sleep(1000);
            Console.WriteLine(".");
            System.Threading.Thread.Sleep(1000);

            do
            {
                Console.WriteLine("");
                Console.WriteLine("----- CAJERO AUTOMATICO -----");
                Console.WriteLine("¿Que accion quiere realizar?");
                Console.WriteLine("1. Mostrar saldo");
                Console.WriteLine("2. Depositar dinero");
                Console.WriteLine("3. Extraer dinero");
                Console.WriteLine("4. Salir del programa");
                Console.WriteLine("-----------------------------");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:

                        Console.WriteLine("");
                        Console.WriteLine("--- MOSTRAR SALDO ---");
                        Console.WriteLine($"Saldo de la cuenta: {saldo}");
                        break;

                    case 2:

                        Console.WriteLine("");
                        Console.WriteLine("--- DEPOSITAR DINERO ---");
                        Console.WriteLine("Ingrese el monto a depositar:");
                        montoDeposito = decimal.Parse(Console.ReadLine());

                        saldo = (saldo + montoDeposito);

                        Console.WriteLine("Deposito realizado.");
                        break;

                    case 3:

                        do
                        {
                            Console.WriteLine("");
                            Console.WriteLine("--- RETIRAR DINERO ---");
                            Console.WriteLine("Ingrese el monto a retirar:");
                            montoRetiro = decimal.Parse(Console.ReadLine());

                            if (montoRetiro < 0)
                            {
                                Console.WriteLine("Error: Ingrese un numero valido");
                                Console.WriteLine("");
                            }
                            else if (montoRetiro > saldo)
                            {
                                Console.WriteLine("El monto del retiro es mayor al saldo disponible");
                                Console.WriteLine("");
                            }
                            else
                            {
                                saldo = (saldo - montoRetiro);
                                Console.WriteLine("Extraccion realizada");
                            }    

                        }
                        while (montoRetiro < 0 || montoRetiro > saldo);
                        break;

                    case 4:

                        Console.WriteLine("");
                        Console.WriteLine("Saliendo del programa, gracias por su uso");
                        break;

                    default:

                        Console.WriteLine("");
                        Console.WriteLine("Intentelo de nuevo, valor ingresado invalido");
                        break;

                }

            }
            while (opcion != 4);

            Console.Write("Saliendo");
            System.Threading.Thread.Sleep(1000);
            Console.Write(".");
            System.Threading.Thread.Sleep(1000);
            Console.Write(".");
            System.Threading.Thread.Sleep(1000);
            Console.Write(".");
            System.Threading.Thread.Sleep(1000);

        }
    }
}
