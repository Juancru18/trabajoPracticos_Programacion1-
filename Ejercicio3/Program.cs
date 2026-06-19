using System;
using System.Configuration;

namespace Ejercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nombreProd;
            bool tieneNumeros;
            int diferentesProd, cantProd;
            float ventaFinal, precioProd, ventaProd, totalVenta = 0, descuento = 0, prodMasCaro = 0;

            Console.WriteLine("----- SISTEMA DE VENTAS DE TIENDA -----");

            Console.WriteLine("Cuantos productos diferentes desea comprar:");

            while (!int.TryParse(Console.ReadLine(), out diferentesProd) || diferentesProd <= 0)
            {
                Console.WriteLine("Error: valor ingresado es invalido, intente denuevo");
                Console.WriteLine("");
                Console.WriteLine("Cuantos productos diferentes desea comprar: ");
            }

            string[] nombres = new string[diferentesProd];
            float[] precios = new float[diferentesProd];
            int[] cantidades = new int[diferentesProd];

            for (int i = 0; i < diferentesProd; i++)
            {
                Console.WriteLine($"--- Producto N° {i + 1} ---");
                do
                {
                    tieneNumeros = false;

                    Console.WriteLine("Ingrese el nombre del producto: ");
                    nombreProd = Console.ReadLine();

                    foreach (char letra in nombreProd)
                    {
                        if (char.IsDigit(letra))
                        {
                            tieneNumeros = true;
                            break;
                        }
                    }

                    if (tieneNumeros)
                    {
                        Console.WriteLine("Error: No se pueden ingresar numero, intente denuevo");
                        Console.WriteLine("");
                    }
                }
                while (tieneNumeros);

                Console.WriteLine("");
                Console.WriteLine("Ingrese el precio del producto: ");

                while (!float.TryParse(Console.ReadLine(), out precioProd) || precioProd <= 0)
                {
                    Console.WriteLine("Error: valor ingresado es invalido, intente denuevo");
                    Console.WriteLine("");
                    Console.WriteLine("Ingrese el precio del producto: ");
                }

                if (precioProd > prodMasCaro)
                { 
                    prodMasCaro = precioProd;
                }

                Console.WriteLine("");
                Console.WriteLine("Ingrese la cantidad del producto que comprara: ");

                while (!int.TryParse(Console.ReadLine(), out cantProd) || cantProd <= 0)
                {
                    Console.WriteLine("Error: valor ingresado es invalido, intente denuevo");
                    Console.WriteLine("");
                    Console.WriteLine("Ingrese la cantidad del producto que comprara: ");
                }

                nombres[i] = nombreProd;
                precios[i] = precioProd;
                cantidades[i] = cantProd;

                ventaProd = (cantProd * precioProd);

                Console.WriteLine("");
                Console.WriteLine($"Precio de los productos: {ventaProd}");

                totalVenta = totalVenta + ventaProd;
            }

            float precioMasCaro = precios[0];
            string productoMasCaro = nombres[0];

            for (int i = 1; i < diferentesProd; i++)
            {
                if (precios[i] > precioMasCaro)
                {
                    precioMasCaro = precios[i];
                    productoMasCaro = nombres[i];
                }
            }

            // Parte final: Resumen

            Console.WriteLine("");
            Console.WriteLine("----- Resumen -----");
            Console.WriteLine("Prod. | Cant. | Precio");
            for (int i = 0; i < nombres.Length; i++)
            {
                Console.WriteLine($"{nombres[i]} - {cantidades[i]} - ${precios[i]}");
            }
            Console.WriteLine($"Producto más caro: {productoMasCaro} (${precioMasCaro})");
            Console.WriteLine($"Costo total del pedido: {totalVenta}");
            if (totalVenta > 1000)
            {
                descuento = totalVenta * 0.1f;
                totalVenta = totalVenta - descuento;
                Console.WriteLine($"Descuento (10% para ventas >1000): {descuento} ");
            }
            else descuento = 0;
            Console.WriteLine($"Costo Final: {totalVenta}");

        }
    }
}
