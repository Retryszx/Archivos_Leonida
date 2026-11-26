using TDAs;

namespace FasesDelProcesamiento
{
    public class Fase6Carrusel
    {
        private Bicola<Pagina> _bicolaPaginas;
        private string _audioBase64;

        public Fase6Carrusel(Bicola<Pagina> bicolaPaginas, string audioBase64)
        {
            _bicolaPaginas = bicolaPaginas;
            _audioBase64 = audioBase64;
        }

        public Pagina PasarYVerSiguientePagina()
        {
            _bicolaPaginas.AgregarAlFinal(_bicolaPaginas.ExtraerFrente());
            return VerPaginaActual();
        }

        public Pagina PasarYVerAnteriorPagina()
        {
            _bicolaPaginas.AgregarAlFrente(_bicolaPaginas.ExtraerFinal());
            return VerPaginaActual();
        }

        public Pagina VerPaginaActual()
        {
            return _bicolaPaginas.VerFrente();
        }

        public string ObtenerAudioBase64()
        {
            return _audioBase64;
        }

    }
}
