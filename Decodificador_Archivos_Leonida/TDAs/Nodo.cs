namespace TDAs
{
    public class Nodo<T> where T : class
    {
        public Nodo<T>? Anterior { get; set; }
        public Nodo<T>? Siguiente;
        public T Dato;
        public Nodo(T dato) => Dato = dato;
    }
}
