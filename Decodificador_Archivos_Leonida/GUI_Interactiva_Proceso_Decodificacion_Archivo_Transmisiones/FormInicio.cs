using Auxiliares;
using FasesDelProcesamiento;
using Microsoft.Win32;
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
        }

        private Fase1LectorDeArchivo Fase1;
        private Fase2EncoladorDeCanales Fase2;
        private Fase3SimuladorRoundRobin Fase3;
        private Fase4DestructorColaEliminados Fase4;
        private Fase5CreadorDeHistoria Fase5;
        private Fase6Carrusel Fase6;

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

            Fase4 = new(Fase3.ColaEliminado);

            //Verificar que la cola de eliminados no esté vacía antes de intentar duplicarla
            if (Fase4.ColaEliminado.EstaVacia())
            {
                MessageBox.Show("La cola de eliminados está vacía. No hay registros para mostrar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                MostrarColaDeRegistrosEnTabla(Fase4.ColaEliminado, dgvVerColaDestruir);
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

            //Se llama al auxiliar encargado de reproducir el audio de fondo, y se le da el Audio en formato BaseX64.
            AudioPlayer.ReproducirBase64(Fase6.ObtenerAudioBase64());

            //Se actualiza la primera pagina del Carrusel
            Pagina paginaAux = Fase6.VerPaginaActual();

            lblDescripcionPaginaActual.Text = paginaAux.Descripcion;
            picImagenPaginaActual.Image = paginaAux.Imagen;
            picImagenPaginaActual.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void btnExtraerDatosHaciaCanales_Click(object sender, EventArgs e)
        {
            Fase2 = new Fase2EncoladorDeCanales(Fase1.TransmisionesTexto);
            Fase2.CrearYEncolarRegistrosEnLosCanales();

            //Se rellenan las tablas con los datos de los Canales correspondientes:
            MostrarColaDeRegistrosEnTabla(Fase2.Canal1, dgvVerCanal1);
            MostrarColaDeRegistrosEnTabla(Fase2.Canal2, dgvVerCanal2);
            MostrarColaDeRegistrosEnTabla(Fase2.Canal3, dgvVerCanal3);

            MessageBox.Show(
                "El proceso y la carga de datos finalizaron correctamente.",
                "Aviso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
                );

            //Se desabilita el boton EXTRAER
            btnExtraerDatosHaciaCanales.Enabled = false;

            //Se habilita el boton para ir a la Fase 3
            btnIrFase3.Enabled = true;
        }

        private void btnVerColaGuardado_Click(object sender, EventArgs e)
        {
            //Mostrar Cola Guardado
            MostrarColaDeRegistrosEnTabla(Fase3.ColaGuardado, dgvVerColaGuardado);

            //Se inhabilita el boton
            btnVerColaGuardado.Enabled = false;

            //Si ya se mostraron las dos Colas de esa Fase 3, se habilita el boton para pasar a la Fase 4.
            //Se verifica entonces si el otro boton ya fue desabilitado.
            if (btnVerColaEliminado.Enabled == false)
            {
                btnIrFase4.Enabled = true;
            }
        }

        private void btnVerColaEliminado_Click(object sender, EventArgs e)
        {
            //Mostrar Cola Eliminado
            MostrarColaDeRegistrosEnTabla(Fase3.ColaEliminado, dgvVerColaEliminado);

            //Se inhabilita el boton
            btnVerColaEliminado.Enabled = false;

            //Si ya se mostraron las dos Colas de esa Fase 3, se habilita el boton para pasar a la Fase 4.
            //Se verifica entonces si el otro boton ya fue desabilitado.
            if (btnVerColaGuardado.Enabled == false)
            {
                btnIrFase4.Enabled = true;
            }
        }

        private void btnDestruirColaEliminado_Click(object sender, EventArgs e)
        {

            //Se pregunta si se desea eliminar la cola de eliminados y en funcion de la respuesta se procede a eliminarla y generar el reporte de eliminados
            var result = MessageBox.Show("¿Desea eliminar la cola de eliminados y generar el reporte?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //Si responde que sí, se procede:
            if (result == DialogResult.Yes)
            {
                string Reporte = Fase4.EliminarYGenerarReporte();

                //Se limpian los datos del DataGridView de eliminados
                dgvVerColaDestruir.Rows.Clear();

                // Mostrar el reporte en un MessageBox
                MessageBox.Show(
                    Reporte,
                    "Reporte de Eliminados",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                    );

                //Se desabilita el boton de DESTRUIR
                btnDestruirColaEliminado.Enabled = false;
                //Se habilita el boton para pasar a la Fase 5
                btnIrFase5.Enabled = true;
            }

            //Si responde que no:
            if (result == DialogResult.No)
            {
                MessageBox.Show(
                    "No se puede avanzar a la siguiente fase hasta que la Cola de Eliminados sea destruida...",
                    "Paso importante",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
            }
        }

        private void btnCrearPaginasCarrusel_Click(object sender, EventArgs e)
        {
            Fase5 = new(Fase3.ColaGuardado);
            Fase5.DecodificarPaginasYAudio();

            if (!Fase5.BicolaPaginas.EstaVacia())
            {
                btnCrearPaginasCarrusel.Enabled = false;
                // Se informa que el preoceso finalizó correctamente.
                MessageBox.Show("El proceso de decodificación de páginas y audio finalizó correctamente.", "Proceso Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            btnIrAlCarrusel.Enabled = true;
        }

        private void btnVerPaginaSiguiente_Click(object sender, EventArgs e)
        {
            VerPaginaSiguiente();
        }

        private void btnVerPaginaAnterior_Click(object sender, EventArgs e)
        {
            VerPaginaAnterior();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (pnlCarrusel.Visible == true)
            {
                if (keyData == Keys.Right)
                {
                    VerPaginaSiguiente();
                    return true;
                }
                if (keyData == Keys.Left)
                {
                    VerPaginaAnterior();
                    return true;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void VerPaginaSiguiente()
        {
            Pagina paginaActual = Fase6.PasarYVerSiguientePagina();

            lblDescripcionPaginaActual.Text = paginaActual.Descripcion;

            picImagenPaginaActual.Image = paginaActual.Imagen;
            picImagenPaginaActual.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void VerPaginaAnterior()
        {
            Pagina paginaActual = Fase6.PasarYVerAnteriorPagina();

            lblDescripcionPaginaActual.Text = paginaActual.Descripcion;

            picImagenPaginaActual.Image = paginaActual.Imagen;
            picImagenPaginaActual.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void MostrarColaDeRegistrosEnTabla(ColaConBicola<Registro> colaRegistros, DataGridView tablaRegistros)
        {
            ColaConBicola<Registro> colaDesechable = colaRegistros.DuplicarCola();
            Registro registroAux;
            //Se agregan tantas filas como registros tenga la cola. Cada campo corresponde a una de las 4 columnas.
            while (!colaDesechable.EstaVacia())
            {
                registroAux = colaDesechable.Desencolar();

                tablaRegistros.Rows.Add(registroAux.Id, registroAux.Canal, registroAux.Operacion, registroAux.Payload.Substring(0, Math.Min(150, registroAux.Payload.Length)));
            }
        }

        private void FormInicio_FormClosed(object sender, FormClosedEventArgs e)
        {
            AudioPlayer.Detener();
        }
    }
}
