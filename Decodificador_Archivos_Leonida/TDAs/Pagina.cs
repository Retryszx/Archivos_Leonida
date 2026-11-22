using System.Drawing;

namespace TDAs
{
    public class Pagina
    {
        public int Numero { get; set; }
        public Image Imagen { get; set; }
        public string Descripcion { get; set; }

        public Pagina(int numero, Image base64, string descripcion)
        {
            Numero = numero;
            Imagen = base64;
            Descripcion = descripcion;
        }
    }
}
