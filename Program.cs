using System;
using System.Collections.Generic;

class Program
{
    static List<Producto> productos = new List<Producto>();
    static List<Proveedor> proveedores = new List<Proveedor>();

    static void Main()
    {
        bool continuar = true;

        Console.WriteLine("=== SISTEMA DE COMPRAS Y COSTOS RETAIL ===");

        while (continuar)
        {
            Console.WriteLine("\nMenú:");
            Console.WriteLine("1 - Agregar Producto");
            Console.WriteLine("2 - Agregar Proveedor");
            Console.WriteLine("3 - Registrar Compra");
            Console.WriteLine("4 - Ver Productos");
            Console.WriteLine("5 - Reporte de Rentabilidad");
            Console.WriteLine("0 - Salir");

            Console.Write("Opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1": AgregarProducto(); break;
                case "2": AgregarProveedor(); break;
                case "3": RegistrarCompra(); break;
                case "4": VerProductos(); break;
                case "5": ReporteRentabilidad(); break;
                case "0": continuar = false; break;
                default: Console.WriteLine("Opción inválida."); break;
            }
        }
    }

    static void AgregarProducto()
    {
        Console.Write("\nNombre del producto: ");
        string nombre = Console.ReadLine();

        Console.Write("Costo unitario: ");
        double costo = double.Parse(Console.ReadLine());

        Producto nuevo = new Producto(nombre, costo);
        productos.Add(nuevo);

        Console.WriteLine("Producto agregado correctamente.");
    }

    static void AgregarProveedor()
    {
        Console.Write("\nNombre del proveedor: ");
        string nombre = Console.ReadLine();

        proveedores.Add(new Proveedor(nombre));
        Console.WriteLine("Proveedor agregado correctamente.");
    }

    static void RegistrarCompra()
    {
        if (productos.Count == 0)
        {
            Console.WriteLine("No hay productos cargados.");
            return;
        }

        Console.WriteLine("\nSeleccione un producto:");
        for (int i = 0; i < productos.Count; i++)
            Console.WriteLine($"{i + 1} - {productos[i].Nombre}");

        int index = int.Parse(Console.ReadLine()) - 1;
        Producto prod = productos[index];

        Console.Write("Cantidad comprada: ");
        int cantidad = int.Parse(Console.ReadLine());

        Console.Write("Proveedor: ");
        string proveedor = Console.ReadLine();

        prod.Stock += cantidad;

        Console.WriteLine("Compra registrada correctamente.");
    }

    static void VerProductos()
    {
        Console.WriteLine("\nLISTA DE PRODUCTOS:");
        foreach (var p in productos)
        {
            Console.WriteLine($"{p.Nombre} | Costo: ${p.Costo} | Stock: {p.Stock}");
        }
    }

    static void ReporteRentabilidad()
    {
        Console.WriteLine("\nREPORTE DE RENTABILIDAD:");
        foreach (var p in productos)
        {
            double precioSugerido = p.Costo * 1.4;
            double ganancia = precioSugerido - p.Costo;
            double margen = (ganancia / precioSugerido) * 100;

            Console.WriteLine($"{p.Nombre} | Costo: ${p.Costo} | Precio sugerido: ${precioSugerido:0.00} | Margen: {margen:0.00}%");
        }
    }
}
