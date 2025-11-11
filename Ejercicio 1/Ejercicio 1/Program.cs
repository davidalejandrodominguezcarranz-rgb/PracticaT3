using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using static Ejercicio_1.Ejercicio1;

namespace Ejercicio_1
{
    class Ejercicio1
    {
        public class Producto
        {
            public string Nombre { get; set; }
            public int CantidadVendida { get; set; }
            public double PrecioUnitario { get; set; }
            public double Subtotal { get; private set; }

            public Producto(string nombre, int cantidad, double precio)
            {
                Nombre = nombre;
                CantidadVendida = cantidad;
                PrecioUnitario = precio;
                CalcularSubtotal();
            }

            public void CalcularSubtotal()
            {
                Subtotal = CantidadVendida * PrecioUnitario;
            }
        }
    }
    class Program
    {
        static Producto[] productos = new Producto[5];
        static int contadorProductos = 0;

        static void Main(string[] args)
        {
            bool salir = false;
            while (!salir)
            {
                MostrarMenu();
                string opcion = Console.ReadLine();
                switch (opcion)
                {
                    case "1":
                        RegistrarProducto();
                        break;
                    case "2":
                        ListarProductos();
                        break;
                    case "3":
                        BuscarProducto();
                        break;
                    case "4":
                        ModificarPrecio();
                        break;
                    case "5":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción inválida. Intente de nuevo.");
                        break;
                }
            }
        }

        static void MostrarMenu()
        {
            Console.WriteLine("\n--- Sistema de Ventas ---");
            Console.WriteLine("1. Registrar producto");
            Console.WriteLine("2. Listar productos y total de venta");
            Console.WriteLine("3. Buscar producto por nombre");
            Console.WriteLine("4. Modificar precio de producto");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");
        }

        static void RegistrarProducto()
        {
            if (contadorProductos < 5)
            {
                Console.Write("Ingrese el nombre del producto: ");
                string nombre = Console.ReadLine();

                // Validación para cantidad (int)
                int cantidad;
                Console.Write("Ingrese la cantidad vendida: ");
                while (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad < 0)
                {
                    Console.Write("Entrada inválida. Ingrese un número entero no negativo para la cantidad: ");
                }

                // Validación para precio (double)
                double precio;
                Console.Write("Ingrese el precio unitario: ");
                while (!double.TryParse(Console.ReadLine(), out precio) || precio < 0)
                {
                    Console.Write("Entrada inválida. Ingrese un número válido (precio >= 0): ");
                }

                productos[contadorProductos] = new Producto(nombre, cantidad, precio);
                contadorProductos++;
                Console.WriteLine("Producto registrado exitosamente.");
            }
            else
            {
                Console.WriteLine("No se pueden registrar más de 5 productos.");
            }
        }

        static void ListarProductos()
        {
            Console.WriteLine("\n--- Lista de Productos ---");
            double totalGeneral = 0;
            for (int i = 0; i < contadorProductos; i++)
            {
                Console.WriteLine($"Nombre: {productos[i].Nombre}, Cantidad: {productos[i].CantidadVendida}, Precio: {productos[i].PrecioUnitario:C}, Subtotal: {productos[i].Subtotal:C}");
                totalGeneral += productos[i].Subtotal;
            }
            Console.WriteLine($"\nTotal General de la Venta: {totalGeneral:C}");
        }

        static void BuscarProducto()
        {
            Console.Write("Ingrese el nombre del producto a buscar: ");
            string nombreBusqueda = Console.ReadLine();
            bool encontrado = false;
            for (int i = 0; i < contadorProductos; i++)
            {
                if (productos[i].Nombre== nombreBusqueda)
                {
                    Console.WriteLine($"Producto encontrado: Nombre: {productos[i].Nombre}, Cantidad: {productos[i].CantidadVendida}, Precio: {productos[i].PrecioUnitario:C}, Subtotal: {productos[i].Subtotal:C}");
                    encontrado = true;
                    break;
                }
            }
            if (!encontrado)
            {
                Console.WriteLine("Producto no encontrado.");
            }
        }

        static void ModificarPrecio()
        {
            Console.Write("Ingrese el nombre del producto a modificar: ");
            string nombreModificar = Console.ReadLine();
            bool encontrado = false;
            for (int i = 0; i < contadorProductos; i++)
            {
                if (productos[i].Nombre == nombreModificar)
                {
                    // Validación para nuevo precio
                    double nuevoPrecio;
                    Console.Write("Ingrese el nuevo precio unitario: ");
                    while (!double.TryParse(Console.ReadLine(), out nuevoPrecio) || nuevoPrecio < 0)
                    {
                        Console.Write("Entrada inválida. Ingrese un número válido que sea mayor que 0: ");
                    }

                    productos[i].PrecioUnitario = nuevoPrecio;
                    productos[i].CalcularSubtotal();
                    Console.WriteLine("Precio modificado exitosamente.");
                    encontrado = true;
                    break;
                }
            }
            if (!encontrado)
            {
                Console.WriteLine("Producto no encontrado.");
            }
        }
    }
}
