using System.Drawing;

namespace TDAs
{
    public class Pagina
    {
        public int Numero { get; set; }
        public Image Imagen { get; set; }
        public string Descripcion { get; set; }

        public Pagina(int numero, Image? imagenBitmap, string descripcion)
        {
            if (imagenBitmap == null) throw new InvalidOperationException("ERROR: Se ha intentado crear una pagina con una imagen que vale NULL."); 

            Numero = numero;
            Imagen = imagenBitmap;
            Descripcion = descripcion;
        }
    }
}
