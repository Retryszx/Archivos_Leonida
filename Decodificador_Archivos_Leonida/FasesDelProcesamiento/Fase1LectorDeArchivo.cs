using System.Text;

namespace FasesDelProcesamiento
{
    public class Fase1LectorDeArchivo
    {
        public string TransmisionesTexto;
        public string VistaPreviaTexto;
        private string _rutaArchivo;

        public Fase1LectorDeArchivo(string direccionArchivoTransmisiones)
        {
            TransmisionesTexto = string.Empty;
            VistaPreviaTexto = string.Empty;
            _rutaArchivo = direccionArchivoTransmisiones;
        }

        public void ActuaizarRutaArchivo(string nuevaRuta)
        {
            _rutaArchivo = nuevaRuta;
        }

        public void LeerArchivoTransmisiones()
        {
            if (!File.Exists(_rutaArchivo))
            {
                throw new FileNotFoundException(message: "No se encontró ningun archivo en la ruta: " + _rutaArchivo);
            }

            TransmisionesTexto = File.ReadAllText(_rutaArchivo);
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
