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
    }
}
