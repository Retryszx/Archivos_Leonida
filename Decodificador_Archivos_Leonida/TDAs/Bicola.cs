using System;
using System.Collections.Generic;
using System.Text;

namespace TDAs
{
    public class Bicola<T> where T : class
    {
        public Nodo<T>? Frente { get; set; }
        public Nodo<T>? Final { get; set; }
        public int Contador { get; set; }

        public Bicola() => Contador = 0;

        public T VerFrente()
        {
            ArgumentNullException.ThrowIfNull(Frente);
            
            return Frente.Dato;
        }

        public T VerFinal()
        {
            ArgumentNullException.ThrowIfNull(Final);
           
            return Final.Dato;
        }

        public int Tamano()
        {
            return Contador;
        }

        public bool EstaVacia()
        {
            return Contador == 0;
        }

        public bool AgregarAlFrente(T dato)
        {
            Nodo<T> nuevoNodo = new(dato);
            if (EstaVacia())
            {
                Frente = nuevoNodo;
                Final = nuevoNodo;
            }
            else
            {
                nuevoNodo.Siguiente = Frente;
                Frente!.Anterior = nuevoNodo;
                Frente = nuevoNodo;
            }

            Contador++;

            return true;
        }

        public bool AgregarAlFinal(T dato)
        {
            Nodo<T> nuevoNodo = new(dato);
            if (EstaVacia())
            {
                Frente = nuevoNodo;
                Final = nuevoNodo;
            }
            else
            {
                nuevoNodo.Anterior = Final;
                Final!.Siguiente = nuevoNodo;
                Final = nuevoNodo;
            }

            Contador++;

            return true;
        }

        public T? ExtraerFrente()
        {
            if (EstaVacia()) return null;

            T datoRetornar = Frente!.Dato;
            Frente = Frente.Siguiente;
            if(Frente == null)
            {
                Final = null;
            }
            else
            {
                Frente.Anterior = null;
            }

            Contador--;

            return datoRetornar;
        }

        public T? ExtraerFinal()
        {
            if (EstaVacia()) return null;

            T datoRetornar = Final!.Dato;
            Final = Final.Anterior;
            if (Final == null)
            {
                Frente = null;
            }
            else
            {
                Final.Siguiente = null;
            }

            Contador--;

            return datoRetornar;
        }


        public string RecorrerYExtraerContenido()
        {
            throw new NotImplementedException();
        }
    }
}
