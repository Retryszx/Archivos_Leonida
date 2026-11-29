using Auxiliares;
using FasesDelProcesamiento;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using TDAs;
using static System.Net.Mime.MediaTypeNames;

namespace GUI_Interactiva_Proceso_Decodificacion_Archivo_Transmisiones
{
    public partial class FormInicio : Form
    {

        public FormInicio()
        {
            InitializeComponent();

            panelFase6.VisibleChanged += FormInicio_VisibleChanged;
        }

        private Fase1LectorDeArchivo Fase1;
        private Fase2EncoladorDeCanales Fase2;
        private ColaConBicola<Registro> colaAux;

        Registro regAux;
        private Fase3SimuladorRoundRobin Fase3;
        private Fase4DestructorColaEliminados Fase4;
        private Fase5CreadorDeHistoria Fase5;
        private Fase6Carrusel Fase6;
        Pagina paginaAux;

        private void btnCargarArchivo_Click(object sender, EventArgs e)
        {
            //Pedirle la ruta del archivo 'transmisiones.txt' al usuario.
            using var dialogo = new OpenFileDialog
            {
                Title = "Seleccionar archivo de transmisiones",
                Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*"
            };

            //Verificamos que haya seleccionado algo.
            //Sino no continuamos y avisamos al usuario.
            if (dialogo.ShowDialog() != DialogResult.OK)
            {
                MessageBox.Show(
                    "Debe seleccionar el archivo 'transmisiones.txt' para poder continuar...",
                    "Lectura fallida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                    );
                return;
            }

            //Validamos que el archivo se llame 'transmisiones.txt'
            //Sino no se continua y se avisa al usuario.
            if (dialogo.SafeFileName != "transmisiones.txt")
            {
                MessageBox.Show(
                    "El archivo seleccionado debe llamarse 'transmisiones.txt' para poder continuar...",
                    "Lectura fallida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                    );
                return;
            }

            Fase1 = new Fase1LectorDeArchivo(dialogo.FileName);

            //Llamar al método LeerArchivoTransmisiones para leer el archivo y generar la vista previa
            Fase1.LeerArchivoTransmisiones();

            //Asignar la vista previa al RichTextBox
            rtbTransmisionesVistaPrevia.Text = Fase1.VistaPreviaTexto;

            //Se habilita el boton para ir a la siguiente fase
            btnIrFase2.Enabled = true;
        }

        private void btnComenzar_Click(object sender, EventArgs e)
        {
            panelInicio.Visible = false;
            panelFase1.Visible = true;
        }

        private void btnIrFase2_Click(object sender, EventArgs e)
        {
            panelFase1.Visible = false;
            panelFase2.Visible = true;
        }

        private void btnIrFase3_Click(object sender, EventArgs e)
        {
            panelFase2.Visible = false;
            panelFase3.Visible = true;

            Fase3 = new(Fase2.Canal1, Fase2.Canal2, Fase2.Canal3);
            Fase3.SimularRoundRobinYClasificarRegistros();
        }

        private void btnIrFase4_Click(object sender, EventArgs e)
        {
            panelFase3.Visible = false;
            panelFase4.Visible = true;

            //Mostrar cola Eliminado
            colaAux = Fase3.ColaEliminado.DuplicarCola();


            //Verificar que la cola de eliminados no esté vacía antes de intentar duplicarla
            if (colaAux.EstaVacia())
            {
                MessageBox.Show("La cola de eliminados está vacía. No hay registros para mostrar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                while (!colaAux.EstaVacia())
                {
                    regAux = colaAux.Desencolar();
                    dgvVerColaEliminado.Rows.Add(regAux.Id, regAux.Canal, regAux.Operacion, regAux.Payload.Substring(0, Math.Min(150, regAux.Payload.Length)));
                    //Console.WriteLine($"Id: {regAux.Id} / Canal: {regAux.Canal} / Operacion: {regAux.Operacion} / Payload: {regAux.Payload}\n");
                }
            }


        }

        private void btnIrFase5_Click(object sender, EventArgs e)
        {
            panelFase4.Visible = false;
            panelFase5.Visible = true;
        }

        private void btnIrAlCarrusel_Click(object sender, EventArgs e)
        {
            Fase6 = new(Fase5.BicolaPaginas, Fase5.AudioBase64);
            panelFase5.Visible = false;
            panelFase6.Visible = true;
        }

        private void btnExtraerDatosHaciaCanales_Click(object sender, EventArgs e)
        {
            rtbTransmisionesVistaPrevia.Text = Fase1.TransmisionesTexto;

            Fase2 = new Fase2EncoladorDeCanales(Fase1.TransmisionesTexto);
            Fase2.CrearYEncolarRegistrosEnLosCanales();

            //ColaConBicola<Registro> colaAux = Fase2.Canal1.DuplicarCola();// Fase2.Canal1.DuplicarCola();
            colaAux = Fase2.Canal1.DuplicarCola();

            MessageBox.Show("El proceso y la carga de datos finalizaron correctamente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // Fase2.Canal1.DuplicarCola();
            //Registro regAux;

            while (!colaAux.EstaVacia())
            {
                regAux = colaAux.Desencolar();
                /*
                //Si operador es igual a IMAGEN muestra la longitud y los primeros 150 caracteres de playload en un mensaje de advertencia.
                if (regAux.Operacion == "IMAGEN")
                {
                    MessageBox.Show($"Longitud del payload: {regAux.Payload.Length}\nContenido del payload: {regAux.Payload.Substring(0, Math.Min(150, regAux.Payload.Length))}", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }*/

                //Console.WriteLine($"Id: {regAux.Id} / Canal: {regAux.Canal} / Operacion: {regAux.Operacion} / Payload: {regAux.Payload}\n");
                dgvVerCanal1.Rows.Add(regAux.Id, regAux.Canal, regAux.Operacion, regAux.Payload.Substring(0, Math.Min(150, regAux.Payload.Length)));
            }

            colaAux = Fase2.Canal2.DuplicarCola();
            while (!colaAux.EstaVacia())
            {
                regAux = colaAux.Desencolar();
                //Console.WriteLine($"Id: {regAux.Id} / Canal: {regAux.Canal} / Operacion: {regAux.Operacion} / Payload: {regAux.Payload}\n");
                dgvVerCanal2.Rows.Add(regAux.Id, regAux.Canal, regAux.Operacion, regAux.Payload.Substring(0, Math.Min(150, regAux.Payload.Length)));
            }

            colaAux = Fase2.Canal3.DuplicarCola();
            while (!colaAux.EstaVacia())
            {
                regAux = colaAux.Desencolar();
                //Console.WriteLine($"Id: {regAux.Id} / Canal: {regAux.Canal} / Operacion: {regAux.Operacion} / Payload: {regAux.Payload}\n");
                dgvVerCanal3.Rows.Add(regAux.Id, regAux.Canal, regAux.Operacion, regAux.Payload.Substring(0, Math.Min(150, regAux.Payload.Length)));
            }

            //Mostrar los registros en el DataGridView
            //No se puede mostrar la cola directamente en el DataGridView
            //Se debe determinar cómo se desea mostrar los registros en el DataGridView. Agregando un metodo para obtener una lista de registros desde la cola y luego asignar esa lista como fuente de datos del DataGridView.
            //MostrarCola(Fase2.Canal1); //--------------------Revisar este metodo para mostrar los registros en el DataGridView

            //Se habilita el boton para ir a la Fase 3
            btnIrFase3.Enabled = true;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            //Mostrar cola Guardado
            colaAux = Fase3.ColaGuardado.DuplicarCola();
            //Console.WriteLine("Registros de COLA GUARDADO:\n");
            while (!colaAux.EstaVacia())
            {
                regAux = colaAux.Desencolar();
                dataGridView4.Rows.Add(regAux.Id, regAux.Canal, regAux.Operacion, regAux.Payload.Substring(0, Math.Min(150, regAux.Payload.Length)));
                //Console.WriteLine($"Id: {regAux.Id} / Canal: {regAux.Canal} / Operacion: {regAux.Operacion} / Payload: {regAux.Payload}\n");
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            colaAux = Fase3.ColaEliminado.DuplicarCola();
            //Console.WriteLine("Registros de COLA ELIMINADO:\n");
            while (!colaAux.EstaVacia())
            {
                regAux = colaAux.Desencolar();
                dataGridView5.Rows.Add(regAux.Id, regAux.Canal, regAux.Operacion, regAux.Payload.Substring(0, Math.Min(150, regAux.Payload.Length)));
                //Console.WriteLine($"Id: {regAux.Id} / Canal: {regAux.Canal} / Operacion: {regAux.Operacion} / Payload: {regAux.Payload}\n");
            }
        }

        private void btnDestruirColaEliminado_Click(object sender, EventArgs e)
        {
            Fase4 = new(Fase3.ColaEliminado);
            //Se pregunta si se desea eliminar la cola de eliminados y en funcion de la respuesta se procede a eliminarla y generar el reporte de eliminados
            var result = MessageBox.Show("¿Desea eliminar la cola de eliminados y generar el reporte?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                string Reporte = Fase4.EliminarYGenerarReporte();
                //Se limpian los datos del DataGridView de eliminados
                dgvVerColaEliminado.Rows.Clear();
                // Mostrar el reporte en un MessageBox
                MessageBox.Show(Reporte, "Reporte de Eliminados", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }

        }

        private void button12_Click(object sender, EventArgs e)
        {
            Fase5 = new(Fase3.ColaGuardado);
            Fase5.DecodificarPaginasYAudio();

            if (!Fase5.BicolaPaginas.EstaVacia())
            {
                btnCrearPaginasCarrusel.Enabled = false;
                // Se informa que el preoceso finalizó correctamente.
                MessageBox.Show("El proceso de decodificación de páginas y audio finalizó correctamente.", "Proceso Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void FormInicio_VisibleChanged(object? sender, EventArgs e)
        {
            if (panelFase6.Visible)
            {
                string AudioBase64 = Fase6.ObtenerAudioBase64();
                paginaAux = Fase6.VerPaginaActual();

                picImagenPaginaActual.Image = paginaAux.Imagen;
                picImagenPaginaActual.SizeMode = PictureBoxSizeMode.Zoom;
                AudioPlayer.ReproducirBase64(AudioBase64);
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            //byte[] bytes = Convert.FromBase64String(reg.Payload);
            //File.WriteAllBytes("imagen_guardada.jpg", bytes);
        }

        private void button14_Click(object sender, EventArgs e)
        {


            lblDescripcionPaginaActual.Text = Fase6.PasarYVerSiguientePagina().Descripcion;
            paginaAux = Fase6.VerPaginaActual();

            picImagenPaginaActual.Image = paginaAux.Imagen;
            picImagenPaginaActual.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void button13_Click(object sender, EventArgs e)
        {
            lblDescripcionPaginaActual.Text = Fase6.PasarYVerAnteriorPagina().Descripcion;
            paginaAux = Fase6.VerPaginaActual();

            picImagenPaginaActual.Image = paginaAux.Imagen;
            picImagenPaginaActual.SizeMode = PictureBoxSizeMode.Zoom;
        }
    }
}
