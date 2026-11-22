using System;
using System.Collections.Generic;
using System.Text;

namespace TDAs
{
    internal class PilaConBicola<T> where T : class
    {
        private Bicola<T> bicolaBase;

        public PilaConBicola()
        {
            bicolaBase = new Bicola<T>();
        }

        public bool Apilar( T dato)
        {
            return bicolaBase.AgregarAlFrente( dato );
        }

        public T? Desapilar()
        {
            return bicolaBase.ExtraerFrente();
        }

        public T VerCima()
        {
            return bicolaBase.VerFrente();
        }

        public int Tamano()
        {
            return bicolaBase.Contador;
        }

        public bool EstaVacia()
        {
            return bicolaBase.EstaVacia();
        }

        public string RecorrerYExtraerContenido()
        {
            throw new NotImplementedException();
        }
    }
}
