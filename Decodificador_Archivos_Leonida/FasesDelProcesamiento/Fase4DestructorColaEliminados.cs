using System.Drawing.Imaging.Effects;
using System.Text;
using TDAs;

namespace FasesDelProcesamiento
{
    public class Fase4DestructorColaEliminados
    {
        public string ReporteEliminados { get; set; }
        public ColaConBicola<Registro> ColaEliminado;

        public Fase4DestructorColaEliminados( ColaConBicola<Registro> colaEliminados)
        {
            ReporteEliminados = string.Empty;
            ColaEliminado = colaEliminados;
        }

        public String EliminarYGenerarReporte()
        {
            Registro regAux;
            var sb = new StringBuilder();

            sb.Append("REPORTE DE REGISTROS ELIMINADOS:\n");

            while (!ColaEliminado.EstaVacia())
            {
                regAux = ColaEliminado.Desencolar();
                sb.Append($"Id: {regAux.Id} / Canal: {regAux.Canal} / Operacion: {regAux.Operacion} / Payload: {regAux.Payload}\n");
            }

            return sb.ToString();
        }

        public ColaConBicola<Registro> DuplicarColaEliminado()
        {
            return ColaEliminado.DuplicarCola();
        }
    }
}
