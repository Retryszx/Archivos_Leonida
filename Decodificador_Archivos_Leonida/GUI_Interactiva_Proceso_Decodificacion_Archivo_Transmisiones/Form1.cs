namespace GUI_Interactiva_Proceso_Decodificacion_Archivo_Transmisiones
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnContinuarSecuencia_Click(object sender, EventArgs e)
        {
            flpSeccionContenido.Controls.Remove(lblNombres);
            lblMensajeActual.Text = "<Seleccione el archivo 'transmisiones.txt'>";
            lblFase1.Enabled = true;
            lblFase1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            
            Button btnCargarArchivo = CrearBotonEstandar("btnCargarArchivo", "Seleccionar el archivo 'transmisiones.txt'");
            
            flpSeccionContenido.Controls.Add(btnCargarArchivo);
        }

        private Button CrearBotonEstandar(string name, string texto)
        {
            Button btnNuevo = new();
            btnNuevo.AutoSize = true;
            btnNuevo.BackColor = Color.DarkOrchid;
            btnNuevo.FlatStyle = FlatStyle.Popup;
            btnNuevo.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNuevo.ForeColor = Color.White;
            btnNuevo.Margin = new Padding(20, 5, 20, 5);
            btnNuevo.MaximumSize = new Size(0, 60);
            btnNuevo.MinimumSize = new Size(0, 50);
            btnNuevo.Name = name;
            btnNuevo.Padding = new Padding(5, 3, 5, 3);
            btnNuevo.Text = texto;
            btnNuevo.UseVisualStyleBackColor = false;

            return btnNuevo;
        }
    }
}
