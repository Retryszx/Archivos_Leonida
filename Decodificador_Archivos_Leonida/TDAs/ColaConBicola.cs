namespace TDAs
{
    public class ColaConBicola<T>
    {
        private Bicola<T> BicolaBase;

        public ColaConBicola()
        {
            BicolaBase = new Bicola<T>();
        }

        public bool Encolar(T dato)
        {
            return BicolaBase.AgregarAlFinal(dato);
        }

        public T Desencolar()
        {
            return BicolaBase.ExtraerFrente();
        }

        public T VerFrente()
        {
            return BicolaBase.VerFrente();
        }

        public int Tamano()
        {
            return BicolaBase.Contador;
        }

        public bool EstaVacia()
        {
            return BicolaBase.EstaVacia();
        }

        //No duplica los datos/elementos , solo crea otra cola que apunta hacia los mismos objetos originales (Registros, por ejemplo)
        public ColaConBicola<T>? DuplicarCola()
        {
            if (EstaVacia()) return null;

            ColaConBicola<T> colaDuplicada = new ColaConBicola<T>();
            Nodo<T>? nodoAux = BicolaBase.Frente;

            while (nodoAux != null)
            {
                colaDuplicada.Encolar(nodoAux.Dato);
                nodoAux = nodoAux.Siguiente;
            }

            return colaDuplicada;
        }
    }
}
