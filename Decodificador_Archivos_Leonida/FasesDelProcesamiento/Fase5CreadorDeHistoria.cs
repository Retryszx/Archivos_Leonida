using System.Drawing;
using System.Text;
using TDAs;

namespace FasesDelProcesamiento
{
    public class Fase5CreadorDeHistoria
    {
        private ColaConBicola<Registro> _colaGuardado;
        public Bicola<Pagina> BicolaPaginas;
        public string AudioBase64;

        public Fase5CreadorDeHistoria(ColaConBicola<Registro> colaGuardado)
        {
            _colaGuardado = colaGuardado;
            BicolaPaginas = new();
            AudioBase64 = string.Empty;
        }

        public bool DecodificarPaginasYAudio()
        {
            Registro regAux;
            Pagina auxPagina;
            Image? imagenActual = null;
            int contadorIndice = 1;

            while (!_colaGuardado.EstaVacia())
            {
                regAux = _colaGuardado.Desencolar();

                switch (regAux.Operacion)
                {
                    case "AUDIO":
                        AudioBase64 = regAux.Payload;
                        break;

                    case "IMAGEN":
                        imagenActual = DecodificarImagenBase64(regAux.Payload);
                        break;

                    case "TEXTO":
                        auxPagina = new(contadorIndice, imagenActual, InvertirTexto(regAux.Payload));
                        contadorIndice++;
                        BicolaPaginas.AgregarAlFinal(auxPagina);
                        break;

                    default:
                        throw new InvalidOperationException("ERROR: Se ha intentado procesar un registro en la FASE 5 desde la ColaGuardado, el cual tenia una operacion invalida.");
                }
            }

            return true;
        }

        private static Image DecodificarImagenBase64(string base64)
        {
            byte[] bytes = Convert.FromBase64String(base64);

            using (var ms = new MemoryStream(bytes))
            using (var imagenTemporal = Image.FromStream(ms))
            {
                return new Bitmap(imagenTemporal);
            }
        }

        private string InvertirTexto(string textoAInvertir)
        {
            using var stringReader = new StringReader(textoAInvertir);
            PilaConBicola<char> pilaInversion = new();
            int codigo;
            char c;
            var stringBuilderTextoInvertido = new StringBuilder();

            while((codigo = stringReader.Read()) != -1)
            {
                c = (char)codigo;
                pilaInversion.Apilar(c);
            }

            while (!pilaInversion.EstaVacia())
            {
                stringBuilderTextoInvertido.Append(pilaInversion.Desapilar());
            }

            return stringBuilderTextoInvertido.ToString();
        }
    }
}
