namespace TDAs
{
    public class Bicola<T>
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

        public T ExtraerFrente()
        {
            if (EstaVacia()) throw new InvalidOperationException("ERROR: Se ha intentado extrae un elemento por el frente de una bicola vacia...");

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

        public T ExtraerFinal()
        {
            if (EstaVacia()) throw new InvalidOperationException("ERROR: Se ha intentado extrae un elemento por el final de una bicola vacia...");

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
