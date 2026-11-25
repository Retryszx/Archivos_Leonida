namespace GUI_Interactiva_Proceso_Decodificacion_Archivo_Transmisiones
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ActualizarAnchoPanelBotones();
        }

        private void flpSeccionContenido_ClientSizeChanged(object sender, EventArgs e)
        {
            ActualizarAnchoPanelBotones();
        }

        private void ActualizarAnchoPanelBotones()
        {
            flpBotones.Width = flpSeccionContenido.ClientSize.Width - flpSeccionContenido.Padding.Right * 2; ;

        }

        private void ActualizarTextoTextBox(TextBox tbx, string contenidoTbx)
        {
            //Se le asigna el texto a mostrar
            tbx.Text = contenidoTbx;

            //Se calcula el tamano que ocupara el nuevo texto:
            Size tamanoTextoNuevo = TextRenderer.MeasureText(tbx.Text, tbx.Font);

            //Se asigna el tamano al textBox mas un margen pequenio:
            tbx.Size = new Size(tamanoTextoNuevo.Width + 16, tamanoTextoNuevo.Height + 10);
        }

        private void ConfiguracionBasicaTextbBox(TextBox tbx, string nombreTextBox)
        {
            tbx.Anchor = AnchorStyles.Top;
            tbx.BackColor = Color.Pink;
            tbx.BorderStyle = BorderStyle.None;
            tbx.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tbx.Multiline = true;
            tbx.Name = nombreTextBox;
            tbx.ReadOnly = true;
            tbx.TabStop = false;
            tbx.TextAlign = HorizontalAlignment.Center;
            tbx.WordWrap = true;
        }
            
        private void btnComenzarFase1_Click(object? sender, EventArgs e)
        {            
            //Se vacia el contenido de la portada, EXCEPTO el panel de botones:
            while (flpSeccionContenido.Controls.Count > 1)
            {
                Control control = flpSeccionContenido.Controls[0];

                if (control.Name == flpBotones.Name) continue;
                flpSeccionContenido.Controls.Remove(control);
                control.Dispose();
            }

            //Se cambian los textos de la cabecera.
            lblFaseActual.Text = "Fase 1";
            lblNombreFaseActual.Text = "Lector del Archivo de Traansmisiones";

            //Se crea la caja de texto que se usara a partir de ahora.
            TextBox tbxDescripcionContenido = new TextBox();

            ConfiguracionBasicaTextbBox(tbxDescripcionContenido, "tbxDescripcionContenido");

            string textoAux = "Presiona el botón para cargar el archivo: 'transmisiones.txt'";
            ActualizarTextoTextBox(tbxDescripcionContenido ,textoAux);

            //Se actualiza el boton Fase para ahora cargar el archivo "transmisiones.txt" por parte del usuario
            btnPrincipal.Text = "Cargar 'transmisiones.txt'";

            //Se agrega el TextBox y El panel de botones se pasa al fondo
            flpSeccionContenido.Controls.Add(tbxDescripcionContenido);
            flpSeccionContenido.Controls.SetChildIndex(flpBotones, flpSeccionContenido.Controls.Count - 1);

            //Se desuscribe el boton del evento viejo, y se suscribe al siguiente evento:
            btnPrincipal.Click -= btnComenzarFase1_Click;
            //btnPrincipal.Click += btnLeerArchivoTransmisiones_Click;
        }
    }
}
