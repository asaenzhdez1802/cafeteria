using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp1
{
    internal class BebidaCaliente : Bebida
    {
        public float Temperatura;

        public float temperatura 
        { 
            get {return Temperatura;}
            set {Temperatura = value;}
        }

        
        
        public BebidaCaliente (string _nombre, string _tamaño, double _precio, float _temperatura) : base (_nombre, _tamaño, _precio)
        {
            Temperatura = _temperatura;
        }

        public BebidaCaliente ()
        {
            Temperatura = 0;
        }
        public override string Preparar()
        {
            return "Preparando un " + Nombre + " caliente a una temperatura de " + Temperatura + " de tamaño "  + tamaño;
        }

    }
}
