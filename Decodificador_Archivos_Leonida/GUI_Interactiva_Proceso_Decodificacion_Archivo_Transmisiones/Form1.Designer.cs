namespace GUI_Interactiva_Proceso_Decodificacion_Archivo_Transmisiones
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            flpSeccionCabecera = new FlowLayoutPanel();
            pnlLblFaseActual = new Panel();
            lblFaseActual = new Label();
            lblNombreFaseActual = new Label();
            flpSeccionContenido = new FlowLayoutPanel();
            tbxCreditos = new TextBox();
            tbxNombres = new TextBox();
            flpBotones = new FlowLayoutPanel();
            btnPrincipal = new Button();
            pnlMargenEntreCabeceraYContenido = new Panel();
            flpSeccionCabecera.SuspendLayout();
            pnlLblFaseActual.SuspendLayout();
            flpSeccionContenido.SuspendLayout();
            flpBotones.SuspendLayout();
            SuspendLayout();
            // 
            // flpSeccionCabecera
            // 
            flpSeccionCabecera.BackColor = Color.MediumOrchid;
            flpSeccionCabecera.Controls.Add(pnlLblFaseActual);
            flpSeccionCabecera.Controls.Add(lblNombreFaseActual);
            flpSeccionCabecera.Dock = DockStyle.Top;
            flpSeccionCabecera.Location = new Point(20, 20);
            flpSeccionCabecera.Name = "flpSeccionCabecera";
            flpSeccionCabecera.Size = new Size(751, 60);
            flpSeccionCabecera.TabIndex = 0;
            // 
            // pnlLblFaseActual
            // 
            pnlLblFaseActual.AutoSize = true;
            pnlLblFaseActual.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlLblFaseActual.BackColor = Color.LavenderBlush;
            pnlLblFaseActual.Controls.Add(lblFaseActual);
            pnlLblFaseActual.Location = new Point(10, 10);
            pnlLblFaseActual.Margin = new Padding(10);
            pnlLblFaseActual.MinimumSize = new Size(0, 40);
            pnlLblFaseActual.Name = "pnlLblFaseActual";
            pnlLblFaseActual.Size = new Size(85, 40);
            pnlLblFaseActual.TabIndex = 0;
            // 
            // lblFaseActual
            // 
            lblFaseActual.AutoSize = true;
            lblFaseActual.BackColor = Color.Transparent;
            lblFaseActual.Font = new Font("Segoe UI Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFaseActual.ForeColor = Color.MidnightBlue;
            lblFaseActual.Location = new Point(3, 5);
            lblFaseActual.Name = "lblFaseActual";
            lblFaseActual.Size = new Size(79, 30);
            lblFaseActual.TabIndex = 1;
            lblFaseActual.Text = "Fase X";
            lblFaseActual.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNombreFaseActual
            // 
            lblNombreFaseActual.AutoSize = true;
            lblNombreFaseActual.BackColor = Color.LavenderBlush;
            lblNombreFaseActual.Dock = DockStyle.Right;
            lblNombreFaseActual.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombreFaseActual.ForeColor = Color.DarkSlateBlue;
            lblNombreFaseActual.Location = new Point(115, 10);
            lblNombreFaseActual.Margin = new Padding(10);
            lblNombreFaseActual.MinimumSize = new Size(0, 40);
            lblNombreFaseActual.Name = "lblNombreFaseActual";
            lblNombreFaseActual.Size = new Size(278, 40);
            lblNombreFaseActual.TabIndex = 1;
            lblNombreFaseActual.Text = "¡Bienvenido al sistema!";
            lblNombreFaseActual.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // flpSeccionContenido
            // 
            flpSeccionContenido.AutoScroll = true;
            flpSeccionContenido.BackColor = Color.DarkOrchid;
            flpSeccionContenido.Controls.Add(tbxCreditos);
            flpSeccionContenido.Controls.Add(tbxNombres);
            flpSeccionContenido.Controls.Add(flpBotones);
            flpSeccionContenido.Dock = DockStyle.Fill;
            flpSeccionContenido.FlowDirection = FlowDirection.TopDown;
            flpSeccionContenido.Location = new Point(20, 95);
            flpSeccionContenido.Name = "flpSeccionContenido";
            flpSeccionContenido.Padding = new Padding(15);
            flpSeccionContenido.Size = new Size(751, 288);
            flpSeccionContenido.TabIndex = 1;
            flpSeccionContenido.WrapContents = false;
            flpSeccionContenido.ClientSizeChanged += flpSeccionContenido_ClientSizeChanged;
            // 
            // tbxCreditos
            // 
            tbxCreditos.Anchor = AnchorStyles.Top;
            tbxCreditos.BackColor = Color.Pink;
            tbxCreditos.BorderStyle = BorderStyle.FixedSingle;
            tbxCreditos.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tbxCreditos.ImeMode = ImeMode.Off;
            tbxCreditos.Location = new Point(66, 25);
            tbxCreditos.Margin = new Padding(10);
            tbxCreditos.Multiline = true;
            tbxCreditos.Name = "tbxCreditos";
            tbxCreditos.ReadOnly = true;
            tbxCreditos.Size = new Size(619, 42);
            tbxCreditos.TabIndex = 0;
            tbxCreditos.TabStop = false;
            tbxCreditos.Text = "Proyecto N°1 Algoritmos y Estructuras de Datos 3";
            tbxCreditos.TextAlign = HorizontalAlignment.Center;
            tbxCreditos.WordWrap = false;
            // 
            // tbxNombres
            // 
            tbxNombres.Anchor = AnchorStyles.Top;
            tbxNombres.BackColor = Color.Pink;
            tbxNombres.BorderStyle = BorderStyle.FixedSingle;
            tbxNombres.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tbxNombres.ImeMode = ImeMode.Off;
            tbxNombres.Location = new Point(168, 80);
            tbxNombres.Multiline = true;
            tbxNombres.Name = "tbxNombres";
            tbxNombres.ReadOnly = true;
            tbxNombres.Size = new Size(414, 75);
            tbxNombres.TabIndex = 0;
            tbxNombres.TabStop = false;
            tbxNombres.Text = "Leonor Gonzales V-32.790.980\r\nSergio Hernández V-32.475.533";
            tbxNombres.TextAlign = HorizontalAlignment.Center;
            tbxNombres.WordWrap = false;
            // 
            // flpBotones
            // 
            flpBotones.BackColor = Color.Transparent;
            flpBotones.Controls.Add(btnPrincipal);
            flpBotones.FlowDirection = FlowDirection.RightToLeft;
            flpBotones.Location = new Point(18, 161);
            flpBotones.Name = "flpBotones";
            flpBotones.Size = new Size(715, 90);
            flpBotones.TabIndex = 3;
            // 
            // btnPrincipal
            // 
            btnPrincipal.Anchor = AnchorStyles.Top;
            btnPrincipal.AutoSize = true;
            btnPrincipal.BackColor = Color.Orange;
            btnPrincipal.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrincipal.Location = new Point(509, 3);
            btnPrincipal.Name = "btnPrincipal";
            btnPrincipal.Size = new Size(203, 73);
            btnPrincipal.TabIndex = 1;
            btnPrincipal.Text = "Comenzar Programa";
            btnPrincipal.UseVisualStyleBackColor = false;
            btnPrincipal.Click += btnComenzarFase1_Click;
            // 
            // pnlMargenEntreCabeceraYContenido
            // 
            pnlMargenEntreCabeceraYContenido.BackColor = Color.Transparent;
            pnlMargenEntreCabeceraYContenido.Dock = DockStyle.Top;
            pnlMargenEntreCabeceraYContenido.Location = new Point(20, 80);
            pnlMargenEntreCabeceraYContenido.MaximumSize = new Size(0, 20);
            pnlMargenEntreCabeceraYContenido.Name = "pnlMargenEntreCabeceraYContenido";
            pnlMargenEntreCabeceraYContenido.Size = new Size(751, 15);
            pnlMargenEntreCabeceraYContenido.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Indigo;
            ClientSize = new Size(791, 403);
            Controls.Add(flpSeccionContenido);
            Controls.Add(pnlMargenEntreCabeceraYContenido);
            Controls.Add(flpSeccionCabecera);
            Name = "Form1";
            Padding = new Padding(20);
            Text = "Form1";
            flpSeccionCabecera.ResumeLayout(false);
            flpSeccionCabecera.PerformLayout();
            pnlLblFaseActual.ResumeLayout(false);
            pnlLblFaseActual.PerformLayout();
            flpSeccionContenido.ResumeLayout(false);
            flpSeccionContenido.PerformLayout();
            flpBotones.ResumeLayout(false);
            flpBotones.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flpSeccionCabecera;
        private FlowLayoutPanel flpSeccionContenido;
        private Panel pnlMargenEntreCabeceraYContenido;
        private Panel pnlLblFaseActual;
        private Label lblFaseActual;
        private TextBox tbxCreditos;
        private Button btnPrincipal;
        private Panel pnlAnchoMaximoParaCentrar;
        private TextBox tbxNombres;
        private FlowLayoutPanel flpBotones;
        private Label lblNombreFaseActual;
    }
}
