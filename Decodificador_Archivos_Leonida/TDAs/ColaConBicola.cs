namespace TDAs
{
    public class ColaConBicola<T> where T : class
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

        public T? Desapilar()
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

        public string RecorrerYExtraerContenido()
        {
            throw new NotImplementedException();
        }
    }
}
