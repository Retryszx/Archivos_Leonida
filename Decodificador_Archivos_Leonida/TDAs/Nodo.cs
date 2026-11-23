namespace TDAs
{
    public class Nodo<T> 
    {
        public Nodo<T>? Anterior { get; set; }
        public Nodo<T>? Siguiente { get; set; }
        public T Dato { get; set; } 
        public Nodo(T dato) => Dato = dato;
    }
}
