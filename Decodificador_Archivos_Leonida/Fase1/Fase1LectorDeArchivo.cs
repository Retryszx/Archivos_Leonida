using System.Text;

namespace FasesDelProceso
{
    public class Fase1LectorDeArchivo
    {
        public string TransmisionesTexto;
        public string VistaPreviaTexto;

        public Fase1LectorDeArchivo()
        {
            TransmisionesTexto = string.Empty;
            VistaPreviaTexto = string.Empty;
        }

        public void LeerArchivoTransmisiones( string rutaArchivo)
        {
            if (!File.Exists(rutaArchivo))
            {
                throw new FileNotFoundException("No se encontró ningun archivo en la ruta: " + rutaArchivo);
            }

            TransmisionesTexto = File.ReadAllText(rutaArchivo);
            VistaPreviaTexto = ExtraerVistaPrevia(TransmisionesTexto);
        }

        private string ExtraerVistaPrevia(string textoOriginal, int maximoPorLinea = 120)
        {
            var sb = new StringBuilder();
            using var lector = new StringReader(textoOriginal);

            while (lector.ReadLine() is { } linea)
            {
                if (linea.Length <= maximoPorLinea)
                {
                    sb.AppendLine(linea);
                }
                else
                {
                    sb.Append(linea.AsSpan(0, maximoPorLinea));
                    sb.AppendLine($"...(+{linea.Length - maximoPorLinea:N0} caracteres)");
                }
            }

            return sb.ToString();
        }
    }
}
