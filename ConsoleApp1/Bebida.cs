using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    class Bebida
{
    
        protected string Nombre;
        protected string Tamaño;
        public double Precio;

        public string nombre
        {
            get { return Nombre; }
            set { Nombre = value; }
        }

        public string tamaño
        {
            get { return Tamaño; }
            set { Tamaño = value; }
        }

        public double precio
        {
            get { return Precio; }
            set 
            { 
                if (value > 0)
                {
                    Precio = value;
                }
                else
                {
                    Precio = -1;
                }

            }
        }

        public Bebida(string _nombre, string _tamaño, double _precio)
        {
            Nombre = _nombre;
            Tamaño = _tamaño;
            Precio = _precio;
        }

        public Bebida()
        {
            Nombre = "";
            Tamaño = "";
            Precio = 0.0;

        }

    
        public virtual string Preparar()
        {
            return "Preparando un " + Nombre + " tamaño " + tamaño + "...";
        }

    
        public void AplicarDescuento(double porcentaje)
        {
            double descuento = precio * (porcentaje / 100);
            precio = precio - descuento;
        }

    
        public void MostrarDescripcion()
        {
            Console.WriteLine("Esto es un " + Nombre + " de tamaño " + Tamaño + " con un costo de $" + Precio);
        }
}
}
