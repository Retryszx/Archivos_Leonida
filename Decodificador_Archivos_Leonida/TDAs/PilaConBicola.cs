namespace TDAs
{
    internal class PilaConBicola<T> where T : class
    {
        private Bicola<T> BicolaBase;

        public PilaConBicola()
        {
            BicolaBase = new Bicola<T>();
        }

        public bool Apilar( T dato)
        {
            return BicolaBase.AgregarAlFrente( dato );
        }

        public T? Desapilar()
        {
            return BicolaBase.ExtraerFrente();
        }

        public T VerCima()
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

        public string RecorrerYExtraerContenido()
        {
            throw new NotImplementedException();
        }
    }
}
