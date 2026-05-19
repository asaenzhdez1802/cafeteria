using System;
using ConsoleApp1;
class Program
{
    static void Main(string[] args)
    {
        // V
        string nombre, tamaño;
        double precio;

        
        Console.WriteLine("Ingrese el nombre de la bebida 1:");
        nombre = Console.ReadLine();

        Console.WriteLine("Ingrese el tamaño:");
        tamaño = Console.ReadLine();

        Console.WriteLine("Ingrese el precio:");
        precio = Convert.ToDouble(Console.ReadLine());

        Bebida bebida1 = new Bebida(nombre, tamaño, precio);

        
        Console.WriteLine("\nIngrese el nombre de la bebida 2:");
        nombre = Console.ReadLine();

        Console.WriteLine("Ingrese el tamaño:");
        tamaño = Console.ReadLine();

        Console.WriteLine("Ingrese el precio:");
        precio = Convert.ToDouble(Console.ReadLine());

        Bebida bebida2 = new Bebida(nombre, tamaño, precio);

        
        Console.WriteLine("\nIngrese el nombre de la bebida 3:");
        nombre = Console.ReadLine();

        Console.WriteLine("Ingrese el tamaño:");
        tamaño = Console.ReadLine();

        Console.WriteLine("Ingrese el precio:");
        precio = Convert.ToDouble(Console.ReadLine());

        Bebida bebida3 = new Bebida(nombre, tamaño, precio);

        
        bebida1.AplicarDescuento(10);

       
        Console.WriteLine("\n Preparación");
        bebida1.Preparar();
        bebida2.Preparar();
        bebida3.Preparar();

        
        Console.WriteLine("\n Descripción de bebida");
        bebida1.MostrarDescripcion();
        bebida2.MostrarDescripcion();
        bebida3.MostrarDescripcion();
    }
}