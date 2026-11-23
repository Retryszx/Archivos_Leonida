using TDAs;

namespace FasesDelProcesamiento
{
    public class Fase3SimuladorRoundRobin
    {
        public ColaConBicola<Registro> ColaGuardado;
        public ColaConBicola<Registro> ColaEliminado;
        private ColaConBicola<Registro> _canal1;
        private ColaConBicola<Registro> _canal2;
        private ColaConBicola<Registro> _canal3;

        public Fase3SimuladorRoundRobin(ColaConBicola<Registro> canal1, ColaConBicola<Registro> canal2, ColaConBicola<Registro> canal3)
        {
            ColaGuardado = new();
            ColaEliminado = new();
            _canal1 = canal1;
            _canal2 = canal2;
            _canal3 = canal3;
        }

        public bool SimularRoundRobinYClasificarRegistros()
        {
            Registro regAux;
            ColaConBicola<Registro> auxCanalTurnoActual;
            ColaConBicola<ColaConBicola<Registro>> colaCanales = new();

            colaCanales.Encolar(_canal1);
            colaCanales.Encolar(_canal2);
            colaCanales.Encolar(_canal3);

            while (!_canal1.EstaVacia() || !_canal2.EstaVacia() || !_canal3.EstaVacia())
            {
                auxCanalTurnoActual = colaCanales.Desencolar();
                colaCanales.Encolar(auxCanalTurnoActual);

                //Si el canal del turno no esta vacio:
                if (!auxCanalTurnoActual.EstaVacia())
                {
                    //Extraemos su registro del frente y hacemos su operacion correspondiente (encolar, invertir...)
                    regAux = auxCanalTurnoActual.Desencolar();

                    switch (regAux.Operacion)
                    {
                        case "TEXTO":
                        case "AUDIO":
                        case "IMAGEN":
                            ColaGuardado.Encolar(regAux);
                            break;

                        case "DESTRUIR":
                            ColaEliminado.Encolar(regAux);
                            break;

                        case "INVERTIR":
                            InvertirColaGuardado();
                            break;

                        default:
                            throw new InvalidOperationException("ERROR: Se ha intentado clasificar en la FASE 3 un registro cuya operacion no se conoce (Es diferente de IMAGEN, TEXTO, AUDIO, DESTRUIR o INVERTIR)");
                    }

                }
            }

            return true;
        }

        private bool InvertirColaGuardado()
        {
            PilaConBicola<Registro> pilaAuxInvertir = new();

            while (!ColaGuardado.EstaVacia())
            {
                pilaAuxInvertir.Apilar(ColaGuardado.Desencolar());
            }

            while (!pilaAuxInvertir.EstaVacia())
            {
                ColaGuardado.Encolar(pilaAuxInvertir.Desapilar());
            }

            return true;
        }
    }
}
