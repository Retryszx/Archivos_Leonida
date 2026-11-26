using System.Text;
using TDAs;

namespace FasesDelProcesamiento
{
    public class Fase2EncoladorDeCanales
    {
        private  string _transmisionesTexto;
        public PilaConBicola<char> PilaSignosAgrupadores;
        public ColaConBicola<Registro> Canal1;
        public ColaConBicola<Registro> Canal2;
        public ColaConBicola<Registro> Canal3;

        public Fase2EncoladorDeCanales(string contenidoTexto)
        {
            _transmisionesTexto = contenidoTexto;
            PilaSignosAgrupadores = new PilaConBicola<char>();
            Canal1 = new ColaConBicola<Registro>();
            Canal2 = new ColaConBicola<Registro>();
            Canal3 = new ColaConBicola<Registro>();
        }

        public bool CrearYEncolarRegistrosEnLosCanales()
        {
            int contador = 0;
            char caracter;
            int codigo;
            var sb = new StringBuilder();
            using var sr = new StringReader(_transmisionesTexto);

            Registro registroAux = new Registro();

            while ( (codigo = sr.Read()) != -1)
            {
                caracter = (char)codigo;
                //CASO 1
                //Si es un signo de apertura.
                if ( EsApertura(caracter))
                {
                    PilaSignosAgrupadores.Apilar(caracter);

                    continue;
                }

                //CASO 2
                //Si es un signo de cierre.
                if ( EsCierre(caracter))
                {
                    //Se verifica que la pareja sea del mismo signo de agrupacion.
                    if ( !SonIguales( PilaSignosAgrupadores.VerCima(), caracter ))
                    {
                        throw new InvalidOperationException("ERROR: El signo de cierre no coincide con el de apertura anterior.");
                    }

                    PilaSignosAgrupadores.Desapilar();
                    contador++;

                    //Se verifica que solo se haya abierto y cerrado una pareja correctamente.
                    if (!PilaSignosAgrupadores.EstaVacia()) throw new InvalidOperationException("ERROR: La pila cerró un par de signos de agrupacion sin haber cerrado un par anterior.");

                    switch (contador)
                    {
                        case 1:
                            registroAux.Id = int.Parse(sb.ToString());
                            sb.Clear();
                            break;

                        case 2:
                            registroAux.Canal = int.Parse(sb.ToString());
                            sb.Clear();
                            break;

                        case 3:
                            registroAux.Operacion = sb.ToString();
                            sb.Clear();
                            break;

                        case 4:
                            registroAux.Payload = sb.ToString();
                            sb.Clear();

                            //Se encola el registro con sus 4 campos ya llenados correctamente, segun al canal que le corresponda.
                            EncolarRegistroEnSuCanal(registroAux);

                            //Se instancia un nuevo registro para no alterar el ya encolado.
                            registroAux = new Registro();

                            //Se reinicia el contador para volver a detectar secuencialmente cada campo del proximo registro
                            contador = 0;

                            break;

                        default:
                            throw new InvalidOperationException("ERROR: El contador de parejas de signos de agrupacion no se ha reiniciado a 0 correctamente.");
                    }
                }

                //CASO 3
                //Si no es ninguno y la pila tiene un signo de apertura.
                if (!PilaSignosAgrupadores.EstaVacia())
                {
                    sb.Append(caracter);

                    continue;
                }
            }

            //Se verifica que al terminar no haya quedado ningun signo por emparejar.
            if (PilaSignosAgrupadores.EstaVacia())
            {
                return true;
            }

            return false;
        }

        private void EncolarRegistroEnSuCanal(Registro reg)
        {
            switch (reg.Canal)
            {
                case 1:
                    Canal1.Encolar(reg);
                    break;

                case 2:
                    Canal2.Encolar(reg);
                    break;

                case 3:
                    Canal3.Encolar(reg);
                    break;

                default:
                    throw new InvalidOperationException($"ERROR: El atributo CANAL de un registro no era válido ({reg.Canal})");
            }

        }

        private bool EsApertura(char c)
        {
            return (c == '(' || c == '[' || c == '{' || c == '<') ;
        }

        private bool EsCierre(char c)
        {
            return (c == ')' || c == ']' || c == '}' || c == '>');
        }

        private bool SonIguales(char apertura, char cierre)
        {
            return (apertura == '(' && cierre == ')' ||
                apertura == '[' && cierre == ']' ||
                apertura == '{' && cierre == '}' ||
                apertura == '<' && cierre == '>'
                );
        }
    }
}
