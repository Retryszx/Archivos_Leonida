using FasesDelProcesamiento;
using TDAs;

//FASE 1

Console.WriteLine("Ejecutando prueba...");

string Ruta = @"C:\Users\diego\Downloads\transmisiones.txt";
Fase1LectorDeArchivo Fase1 = new(Ruta);

Fase1.LeerArchivoTransmisiones();

Console.WriteLine(Fase1.TransmisionesTexto + "\n\n\n\n\n");
Console.WriteLine(Fase1.VistaPreviaTexto);

Console.WriteLine("Finalizando con exito la Fase 1...\n");


//FASE 2

Console.WriteLine("Ejecutando Fase 2...\n");

Fase2EncoladorDeCanales Fase2 = new(Fase1.TransmisionesTexto);
Fase2.CrearYEncolarRegistrosEnLosCanales();

ColaConBicola<Registro> colaAux = Fase2.Canal1.DuplicarCola();
Registro regAux;

Console.WriteLine("Registros del Canal 1:\n");
while (!colaAux.EstaVacia())
{
    regAux = colaAux.Desencolar();
    Console.WriteLine($"Id: {regAux.Id} / Canal: {regAux.Canal} / Operacion: {regAux.Operacion} / Payload: {regAux.Payload}\n");
}

colaAux = Fase2.Canal2.DuplicarCola();
Console.WriteLine("Registros del Canal 2:\n");
while (!colaAux.EstaVacia())
{
    regAux = colaAux.Desencolar();
    Console.WriteLine($"Id: {regAux.Id} / Canal: {regAux.Canal} / Operacion: {regAux.Operacion} / Payload: {regAux.Payload}\n");
}

colaAux = Fase2.Canal3.DuplicarCola();
Console.WriteLine("Registros del Canal 3:\n");
while (!colaAux.EstaVacia())
{
    regAux = colaAux.Desencolar();
    Console.WriteLine($"Id: {regAux.Id} / Canal: {regAux.Canal} / Operacion: {regAux.Operacion} / Payload: {regAux.Payload}\n");
}

Console.WriteLine("Finalizando con exito la Fase 2...\n");

Console.WriteLine("Comenzando la Fase 3...\n");


//FASE 3

Fase3SimuladorRoundRobin Fase3 = new(Fase2.Canal1, Fase2.Canal2, Fase2.Canal3);
Fase3.SimularRoundRobinYClasificarRegistros();

//Mostrar cola Guardado
colaAux = Fase3.ColaGuardado.DuplicarCola();
Console.WriteLine("Registros de COLA GUARDADO:\n");
while (!colaAux.EstaVacia())
{
    regAux = colaAux.Desencolar();
    Console.WriteLine($"Id: {regAux.Id} / Canal: {regAux.Canal} / Operacion: {regAux.Operacion} / Payload: {regAux.Payload}\n");
}

//Mostrar cola Eliminado
colaAux = Fase3.ColaEliminado.DuplicarCola();
Console.WriteLine("Registros de COLA ELIMINADO:\n");
while (!colaAux.EstaVacia())
{
    regAux = colaAux.Desencolar();
    Console.WriteLine($"Id: {regAux.Id} / Canal: {regAux.Canal} / Operacion: {regAux.Operacion} / Payload: {regAux.Payload}\n");
}

//FASE 4
Fase4DestructorColaEliminados Fase4 = new(Fase3.ColaEliminado);
string Reporte = Fase4.EliminarYGenerarReporte();

Console.WriteLine(Reporte);

//FASE 5
Fase5CreadorDeHistoria Fase5 = new(Fase3.ColaGuardado);
Fase5.DecodificarPaginasYAudio();

//FASE 6
Fase6Carrusel Fase6 = new(Fase5.BicolaPaginas, Fase5.AudioBase64);
Console.WriteLine(Fase6.ObtenerAudioBase64());

Pagina paginaAux = Fase6.VerPaginaActual();
Console.WriteLine(paginaAux.Descripcion);

int i;
for(i = 0; i < 10; i++)
{
    Console.WriteLine(Fase6.PasarYVerSiguientePagina().Descripcion);
}

for (i = 0; i < 22; i++)
{
    Console.WriteLine(Fase6.PasarYVerAnteriorPagina().Descripcion);
}

Console.WriteLine("Prueba del programa finalizada...");