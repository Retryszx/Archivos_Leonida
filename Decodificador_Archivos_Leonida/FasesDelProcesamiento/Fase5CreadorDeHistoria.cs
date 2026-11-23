using System.Drawing;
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
                        auxPagina = new(contadorIndice, imagenActual, regAux.Payload);
                        contadorIndice++;
                        BicolaPaginas.AgregarAlFrente(auxPagina);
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

    }
}
