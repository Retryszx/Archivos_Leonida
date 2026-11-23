using TDAs;

namespace FasesDelProcesamiento
{
    public class Fase3SimuladorRoundRobin
    {
        public ColaConBicola<Registro> ColaGuardado;
        public ColaConBicola<Registro> ColaEliminado;

        public Fase3SimuladorRoundRobin()
        {
            ColaGuardado = new();
            ColaEliminado = new();
        }

        public bool SimularRoundRobinYClasificarRegistros(ColaConBicola<Registro> canal1, ColaConBicola<Registro> canal2, ColaConBicola<Registro> canal3)
        {
            Registro regAux;
            ColaConBicola<Registro> auxCanalTurnoActual;
            ColaConBicola<ColaConBicola<Registro>> colaCanales = new();

            colaCanales.Encolar(canal1);
            colaCanales.Encolar(canal2);
            colaCanales.Encolar(canal3);

            while (!canal1.EstaVacia() || !canal2.EstaVacia() || !canal3.EstaVacia())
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
