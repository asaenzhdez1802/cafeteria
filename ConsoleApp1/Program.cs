using System;
using ConsoleApp1;
class Program
{
    static void Main(string[] args)
    {
        
        string nombre, tamaño;
        double precio;

        List<Bebida> pedido = new List<Bebida>();
        pedido.Add(new BebidaCaliente("Cafe Americano", "Grande", 45.50, 90f));
        pedido.Add(new BebidaCaliente("Chocolate Caliente", "Mediano", 50.00, 85));
        pedido.Add(new BebidaFria("Frape de Capuchino", "Grande", 65.00, 5));
        pedido.Add(new BebidaFria("Cafe Frio", "Grande", 40.50, 6));
        pedido.Add(new BebidaFria("Té ", "Grande", 35.00, 4));


        foreach (Bebida bebida in pedido)
        {
            
            Console.WriteLine(bebida.Preparar());

            if (bebida is BebidaCaliente caliente)
            {
                if (caliente.Temperatura > 88)
                {
                    Console.WriteLine("¡Cuidado, su bebida esta MUY Caliente!");
                }
            }

            Console.WriteLine();
        }

        double total = 0;

        foreach (Bebida bebida in pedido)
        {
            total += bebida.Precio;
        }

        Console.WriteLine("TOTAL DEL PEDIDO: $" + total);

        Console.ReadKey();




    }
}