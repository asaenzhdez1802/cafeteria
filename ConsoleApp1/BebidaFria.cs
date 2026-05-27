using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ConsoleApp1
{
    internal class BebidaFria : Bebida
    {
        private int cantidadHielo;

        public int cantidad_hielo
        {
            get { return cantidadHielo; }
            set 
            {   if(value > 0)
                {
                    cantidadHielo = value;
                }
                else
                {
                    cantidadHielo = -1;
                }

                
                
            }
        }



        public BebidaFria(string _nombre, string _tamaño, double _precio, int _cantidadHielo) : base(_nombre, _tamaño, _precio)
        {
            cantidadHielo = _cantidadHielo;
        }

        public BebidaFria()
        {
            cantidadHielo = 0;
        }
        public override string Preparar()
        {
            return "Preparando un " + Nombre + " Helado con " + cantidadHielo + " cubos de hielo con tamaño " + tamaño;
        }

    }
}
