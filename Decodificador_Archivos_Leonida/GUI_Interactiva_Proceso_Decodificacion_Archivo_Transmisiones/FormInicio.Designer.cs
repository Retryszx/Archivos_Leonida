namespace GUI_Interactiva_Proceso_Decodificacion_Archivo_Transmisiones
{
    partial class FormInicio
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormInicio));
            panelInicio = new Panel();
            btnComenzar = new Button();
            lblBienvenida = new Label();
            lblNombres = new Label();
            panelFase1 = new Panel();
            btnIrFase2 = new Button();
            rtbTransmisionesVistaPrevia = new RichTextBox();
            btnCargarArchivo = new Button();
            lblTituloFase1 = new Label();
            panelFase2 = new Panel();
            btnExtraerDatosHaciaCanales = new Button();
            btnIrFase3 = new Button();
            tbc3Canales = new TabControl();
            tpCanal1 = new TabPage();
            dgvVerCanal1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            lblTpCanal1 = new Label();
            tpCanal2 = new TabPage();
            dgvVerCanal2 = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            lblTpCanal2 = new Label();
            tpCanal3 = new TabPage();
            dgvVerCanal3 = new DataGridView();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            lblTpCanal3 = new Label();
            lblTituloFase2 = new Label();
            registroBindingSource = new BindingSource(components);
            panelFase3 = new Panel();
            tbcGuardadoYEliminado = new TabControl();
            tpColaGuardado = new TabPage();
            button9 = new Button();
            dataGridView4 = new DataGridView();
            dataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn11 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn12 = new DataGridViewTextBoxColumn();
            tpColaEliminado = new TabPage();
            button10 = new Button();
            dataGridView5 = new DataGridView();
            dataGridViewTextBoxColumn13 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn14 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn15 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn16 = new DataGridViewTextBoxColumn();
            btnIrFase4 = new Button();
            lblTituloFase3 = new Label();
            panelFase4 = new Panel();
            pnlColaEliminadoVistaPrevia = new Panel();
            lblPnlColaEliminado = new Label();
            btnDestruirColaEliminado = new Button();
            dgvVerColaEliminado = new DataGridView();
            dataGridViewTextBoxColumn17 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn18 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn19 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn20 = new DataGridViewTextBoxColumn();
            btnIrFase5 = new Button();
            lblTituloFase4 = new Label();
            panelFase5 = new Panel();
            btnCrearPaginasCarrusel = new Button();
            btnIrAlCarrusel = new Button();
            lblTituloFase5 = new Label();
            panelFase6 = new Panel();
            panel2 = new Panel();
            lblDescripcionPaginaActual = new Label();
            button15 = new Button();
            btnVerPaginaSiguiente = new Button();
            btnVerPaginaAnterior = new Button();
            picImagenPaginaActual = new PictureBox();
            lblTituloFase6 = new Label();
            panelInicio.SuspendLayout();
            panelFase1.SuspendLayout();
            panelFase2.SuspendLayout();
            tbc3Canales.SuspendLayout();
            tpCanal1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVerCanal1).BeginInit();
            tpCanal2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVerCanal2).BeginInit();
            tpCanal3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVerCanal3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)registroBindingSource).BeginInit();
            panelFase3.SuspendLayout();
            tbcGuardadoYEliminado.SuspendLayout();
            tpColaGuardado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView4).BeginInit();
            tpColaEliminado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView5).BeginInit();
            panelFase4.SuspendLayout();
            pnlColaEliminadoVistaPrevia.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVerColaEliminado).BeginInit();
            panelFase5.SuspendLayout();
            panelFase6.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picImagenPaginaActual).BeginInit();
            SuspendLayout();
            // 
            // panelInicio
            // 
            panelInicio.BackColor = SystemColors.ActiveCaptionText;
            panelInicio.Controls.Add(btnComenzar);
            panelInicio.Controls.Add(lblBienvenida);
            panelInicio.Controls.Add(lblNombres);
            panelInicio.Location = new Point(2, -7);
            panelInicio.Margin = new Padding(3, 2, 3, 2);
            panelInicio.Name = "panelInicio";
            panelInicio.Size = new Size(868, 430);
            panelInicio.TabIndex = 0;
            // 
            // btnComenzar
            // 
            btnComenzar.BackColor = Color.DarkOrchid;
            btnComenzar.Cursor = Cursors.Hand;
            btnComenzar.FlatStyle = FlatStyle.Popup;
            btnComenzar.Font = new Font("Segoe UI Black", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnComenzar.ForeColor = Color.Gold;
            btnComenzar.Location = new Point(723, 362);
            btnComenzar.Margin = new Padding(3, 2, 3, 2);
            btnComenzar.Name = "btnComenzar";
            btnComenzar.Size = new Size(112, 40);
            btnComenzar.TabIndex = 3;
            btnComenzar.Text = "Comenzar...";
            btnComenzar.UseVisualStyleBackColor = false;
            btnComenzar.Click += btnComenzar_Click;
            // 
            // lblBienvenida
            // 
            lblBienvenida.Font = new Font("Segoe UI Black", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBienvenida.ForeColor = Color.HotPink;
            lblBienvenida.Location = new Point(27, 216);
            lblBienvenida.Margin = new Padding(0);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Size = new Size(818, 108);
            lblBienvenida.TabIndex = 2;
            lblBienvenida.Text = "<Bienvenido a el Sistema Decodificador de Transmisiones>";
            lblBienvenida.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNombres
            // 
            lblNombres.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombres.ForeColor = Color.Thistle;
            lblNombres.Location = new Point(19, 25);
            lblNombres.Margin = new Padding(0);
            lblNombres.Name = "lblNombres";
            lblNombres.Size = new Size(800, 193);
            lblNombres.TabIndex = 1;
            lblNombres.Text = resources.GetString("lblNombres.Text");
            lblNombres.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelFase1
            // 
            panelFase1.BackColor = SystemColors.ActiveCaptionText;
            panelFase1.Controls.Add(btnIrFase2);
            panelFase1.Controls.Add(rtbTransmisionesVistaPrevia);
            panelFase1.Controls.Add(btnCargarArchivo);
            panelFase1.Controls.Add(lblTituloFase1);
            panelFase1.Location = new Point(0, -5);
            panelFase1.Margin = new Padding(3, 2, 3, 2);
            panelFase1.Name = "panelFase1";
            panelFase1.Size = new Size(873, 428);
            panelFase1.TabIndex = 4;
            // 
            // btnIrFase2
            // 
            btnIrFase2.BackColor = Color.DarkOrchid;
            btnIrFase2.Cursor = Cursors.Hand;
            btnIrFase2.Enabled = false;
            btnIrFase2.FlatStyle = FlatStyle.Popup;
            btnIrFase2.Font = new Font("Segoe UI Black", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIrFase2.ForeColor = Color.Gold;
            btnIrFase2.Location = new Point(703, 378);
            btnIrFase2.Margin = new Padding(3, 2, 3, 2);
            btnIrFase2.Name = "btnIrFase2";
            btnIrFase2.Size = new Size(154, 37);
            btnIrFase2.TabIndex = 3;
            btnIrFase2.Text = "Siguiente (Fase 2)";
            btnIrFase2.UseVisualStyleBackColor = true;
            btnIrFase2.Click += btnIrFase2_Click;
            // 
            // rtbTransmisionesVistaPrevia
            // 
            rtbTransmisionesVistaPrevia.BackColor = Color.LavenderBlush;
            rtbTransmisionesVistaPrevia.Font = new Font("Segoe UI", 7.5F);
            rtbTransmisionesVistaPrevia.Location = new Point(16, 100);
            rtbTransmisionesVistaPrevia.Margin = new Padding(3, 2, 3, 2);
            rtbTransmisionesVistaPrevia.Name = "rtbTransmisionesVistaPrevia";
            rtbTransmisionesVistaPrevia.Size = new Size(841, 266);
            rtbTransmisionesVistaPrevia.TabIndex = 2;
            rtbTransmisionesVistaPrevia.Text = "";
            // 
            // btnCargarArchivo
            // 
            btnCargarArchivo.BackColor = Color.ForestGreen;
            btnCargarArchivo.Cursor = Cursors.Hand;
            btnCargarArchivo.FlatStyle = FlatStyle.Popup;
            btnCargarArchivo.Font = new Font("Segoe UI Black", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCargarArchivo.ForeColor = Color.Yellow;
            btnCargarArchivo.Location = new Point(16, 62);
            btnCargarArchivo.Margin = new Padding(3, 2, 3, 2);
            btnCargarArchivo.Name = "btnCargarArchivo";
            btnCargarArchivo.Size = new Size(258, 31);
            btnCargarArchivo.TabIndex = 1;
            btnCargarArchivo.Text = "Cargar Archivo...";
            btnCargarArchivo.UseVisualStyleBackColor = false;
            btnCargarArchivo.Click += btnCargarArchivo_Click;
            // 
            // lblTituloFase1
            // 
            lblTituloFase1.BackColor = Color.DarkOrchid;
            lblTituloFase1.FlatStyle = FlatStyle.Popup;
            lblTituloFase1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloFase1.ForeColor = Color.White;
            lblTituloFase1.Location = new Point(288, 15);
            lblTituloFase1.Name = "lblTituloFase1";
            lblTituloFase1.Size = new Size(301, 37);
            lblTituloFase1.TabIndex = 0;
            lblTituloFase1.Text = "FASE 1. Cargar Archivo  (transmisiones.txt)";
            lblTituloFase1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelFase2
            // 
            panelFase2.BackColor = SystemColors.ActiveCaptionText;
            panelFase2.Controls.Add(btnExtraerDatosHaciaCanales);
            panelFase2.Controls.Add(btnIrFase3);
            panelFase2.Controls.Add(tbc3Canales);
            panelFase2.Controls.Add(lblTituloFase2);
            panelFase2.Location = new Point(2, -3);
            panelFase2.Margin = new Padding(3, 2, 3, 2);
            panelFase2.Name = "panelFase2";
            panelFase2.Size = new Size(868, 426);
            panelFase2.TabIndex = 6;
            // 
            // btnExtraerDatosHaciaCanales
            // 
            btnExtraerDatosHaciaCanales.BackColor = Color.ForestGreen;
            btnExtraerDatosHaciaCanales.Cursor = Cursors.Hand;
            btnExtraerDatosHaciaCanales.FlatStyle = FlatStyle.Popup;
            btnExtraerDatosHaciaCanales.Font = new Font("Segoe UI Black", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExtraerDatosHaciaCanales.ForeColor = Color.Yellow;
            btnExtraerDatosHaciaCanales.Location = new Point(18, 56);
            btnExtraerDatosHaciaCanales.Margin = new Padding(3, 2, 3, 2);
            btnExtraerDatosHaciaCanales.Name = "btnExtraerDatosHaciaCanales";
            btnExtraerDatosHaciaCanales.Size = new Size(198, 26);
            btnExtraerDatosHaciaCanales.TabIndex = 3;
            btnExtraerDatosHaciaCanales.Text = "Extraer Datos";
            btnExtraerDatosHaciaCanales.UseVisualStyleBackColor = true;
            btnExtraerDatosHaciaCanales.Click += btnExtraerDatosHaciaCanales_Click;
            // 
            // btnIrFase3
            // 
            btnIrFase3.BackColor = Color.DarkOrchid;
            btnIrFase3.Enabled = false;
            btnIrFase3.FlatStyle = FlatStyle.Popup;
            btnIrFase3.Font = new Font("Segoe UI Black", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIrFase3.ForeColor = Color.Gold;
            btnIrFase3.Location = new Point(702, 381);
            btnIrFase3.Margin = new Padding(3, 2, 3, 2);
            btnIrFase3.Name = "btnIrFase3";
            btnIrFase3.Size = new Size(154, 36);
            btnIrFase3.TabIndex = 2;
            btnIrFase3.Text = "Siguiente (Fase 3)";
            btnIrFase3.UseVisualStyleBackColor = true;
            btnIrFase3.Click += btnIrFase3_Click;
            // 
            // tbc3Canales
            // 
            tbc3Canales.Controls.Add(tpCanal1);
            tbc3Canales.Controls.Add(tpCanal2);
            tbc3Canales.Controls.Add(tpCanal3);
            tbc3Canales.Location = new Point(18, 92);
            tbc3Canales.Margin = new Padding(3, 2, 3, 2);
            tbc3Canales.Name = "tbc3Canales";
            tbc3Canales.SelectedIndex = 0;
            tbc3Canales.Size = new Size(837, 280);
            tbc3Canales.TabIndex = 1;
            // 
            // tpCanal1
            // 
            tpCanal1.BackColor = Color.LavenderBlush;
            tpCanal1.Controls.Add(dgvVerCanal1);
            tpCanal1.Controls.Add(lblTpCanal1);
            tpCanal1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tpCanal1.Location = new Point(4, 24);
            tpCanal1.Margin = new Padding(3, 2, 3, 2);
            tpCanal1.Name = "tpCanal1";
            tpCanal1.Padding = new Padding(3, 2, 3, 2);
            tpCanal1.Size = new Size(829, 252);
            tpCanal1.TabIndex = 0;
            tpCanal1.Text = "CANAL 1";
            // 
            // dgvVerCanal1
            // 
            dgvVerCanal1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVerCanal1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4 });
            dgvVerCanal1.Location = new Point(7, 45);
            dgvVerCanal1.Margin = new Padding(3, 2, 3, 2);
            dgvVerCanal1.Name = "dgvVerCanal1";
            dgvVerCanal1.RowHeadersWidth = 51;
            dgvVerCanal1.Size = new Size(816, 202);
            dgvVerCanal1.TabIndex = 2;
            // 
            // Column1
            // 
            Column1.HeaderText = "ID";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "Canal";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Operador";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "payload";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 500;
            // 
            // lblTpCanal1
            // 
            lblTpCanal1.AutoSize = true;
            lblTpCanal1.ForeColor = Color.Navy;
            lblTpCanal1.Location = new Point(7, 14);
            lblTpCanal1.Name = "lblTpCanal1";
            lblTpCanal1.Size = new Size(168, 21);
            lblTpCanal1.TabIndex = 0;
            lblTpCanal1.Text = "Registros del Canal 1";
            // 
            // tpCanal2
            // 
            tpCanal2.BackColor = Color.LavenderBlush;
            tpCanal2.Controls.Add(dgvVerCanal2);
            tpCanal2.Controls.Add(lblTpCanal2);
            tpCanal2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tpCanal2.Location = new Point(4, 24);
            tpCanal2.Margin = new Padding(3, 2, 3, 2);
            tpCanal2.Name = "tpCanal2";
            tpCanal2.Padding = new Padding(3, 2, 3, 2);
            tpCanal2.Size = new Size(829, 252);
            tpCanal2.TabIndex = 1;
            tpCanal2.Text = "CANAL 2";
            // 
            // dgvVerCanal2
            // 
            dgvVerCanal2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVerCanal2.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4 });
            dgvVerCanal2.Location = new Point(7, 45);
            dgvVerCanal2.Margin = new Padding(3, 2, 3, 2);
            dgvVerCanal2.Name = "dgvVerCanal2";
            dgvVerCanal2.RowHeadersWidth = 51;
            dgvVerCanal2.Size = new Size(816, 202);
            dgvVerCanal2.TabIndex = 3;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "ID";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.Width = 125;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Canal";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.Width = 125;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Operador";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.Width = 125;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "payload";
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.Width = 500;
            // 
            // lblTpCanal2
            // 
            lblTpCanal2.AutoSize = true;
            lblTpCanal2.ForeColor = Color.Navy;
            lblTpCanal2.Location = new Point(7, 14);
            lblTpCanal2.Name = "lblTpCanal2";
            lblTpCanal2.Size = new Size(168, 21);
            lblTpCanal2.TabIndex = 0;
            lblTpCanal2.Text = "Registros del Canal 2";
            // 
            // tpCanal3
            // 
            tpCanal3.BackColor = Color.LavenderBlush;
            tpCanal3.Controls.Add(dgvVerCanal3);
            tpCanal3.Controls.Add(lblTpCanal3);
            tpCanal3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tpCanal3.Location = new Point(4, 24);
            tpCanal3.Margin = new Padding(3, 2, 3, 2);
            tpCanal3.Name = "tpCanal3";
            tpCanal3.Padding = new Padding(3, 2, 3, 2);
            tpCanal3.Size = new Size(829, 252);
            tpCanal3.TabIndex = 2;
            tpCanal3.Text = "CANAL 3";
            // 
            // dgvVerCanal3
            // 
            dgvVerCanal3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVerCanal3.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8 });
            dgvVerCanal3.Location = new Point(7, 45);
            dgvVerCanal3.Margin = new Padding(3, 2, 3, 2);
            dgvVerCanal3.Name = "dgvVerCanal3";
            dgvVerCanal3.RowHeadersWidth = 51;
            dgvVerCanal3.Size = new Size(816, 202);
            dgvVerCanal3.TabIndex = 3;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "ID";
            dataGridViewTextBoxColumn5.MinimumWidth = 6;
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.Width = 125;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.HeaderText = "Canal";
            dataGridViewTextBoxColumn6.MinimumWidth = 6;
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.Width = 125;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.HeaderText = "Operador";
            dataGridViewTextBoxColumn7.MinimumWidth = 6;
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.Width = 125;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.HeaderText = "payload";
            dataGridViewTextBoxColumn8.MinimumWidth = 6;
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            dataGridViewTextBoxColumn8.Width = 500;
            // 
            // lblTpCanal3
            // 
            lblTpCanal3.AutoSize = true;
            lblTpCanal3.ForeColor = Color.Navy;
            lblTpCanal3.Location = new Point(7, 14);
            lblTpCanal3.Name = "lblTpCanal3";
            lblTpCanal3.Size = new Size(168, 21);
            lblTpCanal3.TabIndex = 0;
            lblTpCanal3.Text = "Registros del Canal 3";
            // 
            // lblTituloFase2
            // 
            lblTituloFase2.BackColor = Color.DarkOrchid;
            lblTituloFase2.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloFase2.ForeColor = Color.White;
            lblTituloFase2.Location = new Point(273, 11);
            lblTituloFase2.Name = "lblTituloFase2";
            lblTituloFase2.Size = new Size(320, 39);
            lblTituloFase2.TabIndex = 0;
            lblTituloFase2.Text = "FASE 2. Extraccion de Datos";
            lblTituloFase2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // registroBindingSource
            // 
            registroBindingSource.DataSource = typeof(TDAs.Registro);
            // 
            // panelFase3
            // 
            panelFase3.BackColor = SystemColors.ActiveCaptionText;
            panelFase3.Controls.Add(tbcGuardadoYEliminado);
            panelFase3.Controls.Add(btnIrFase4);
            panelFase3.Controls.Add(lblTituloFase3);
            panelFase3.Location = new Point(0, 1);
            panelFase3.Margin = new Padding(3, 2, 3, 2);
            panelFase3.Name = "panelFase3";
            panelFase3.Size = new Size(870, 422);
            panelFase3.TabIndex = 7;
            // 
            // tbcGuardadoYEliminado
            // 
            tbcGuardadoYEliminado.Controls.Add(tpColaGuardado);
            tbcGuardadoYEliminado.Controls.Add(tpColaEliminado);
            tbcGuardadoYEliminado.Location = new Point(10, 78);
            tbcGuardadoYEliminado.Margin = new Padding(3, 2, 3, 2);
            tbcGuardadoYEliminado.Name = "tbcGuardadoYEliminado";
            tbcGuardadoYEliminado.SelectedIndex = 0;
            tbcGuardadoYEliminado.Size = new Size(848, 284);
            tbcGuardadoYEliminado.SizeMode = TabSizeMode.Fixed;
            tbcGuardadoYEliminado.TabIndex = 2;
            // 
            // tpColaGuardado
            // 
            tpColaGuardado.BackColor = Color.LavenderBlush;
            tpColaGuardado.Controls.Add(button9);
            tpColaGuardado.Controls.Add(dataGridView4);
            tpColaGuardado.Location = new Point(4, 24);
            tpColaGuardado.Margin = new Padding(3, 2, 3, 2);
            tpColaGuardado.Name = "tpColaGuardado";
            tpColaGuardado.Padding = new Padding(3, 2, 3, 2);
            tpColaGuardado.Size = new Size(840, 256);
            tpColaGuardado.TabIndex = 0;
            tpColaGuardado.Text = "Cola Guardado";
            // 
            // button9
            // 
            button9.BackColor = Color.Gray;
            button9.Cursor = Cursors.No;
            button9.FlatAppearance.BorderColor = Color.DimGray;
            button9.FlatAppearance.BorderSize = 3;
            button9.Location = new Point(16, 16);
            button9.Margin = new Padding(3, 2, 3, 2);
            button9.Name = "button9";
            button9.Size = new Size(227, 22);
            button9.TabIndex = 4;
            button9.Text = "Mostrar Cola Guardado";
            button9.UseVisualStyleBackColor = false;
            button9.Click += button9_Click;
            // 
            // dataGridView4
            // 
            dataGridView4.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView4.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn9, dataGridViewTextBoxColumn10, dataGridViewTextBoxColumn11, dataGridViewTextBoxColumn12 });
            dataGridView4.Location = new Point(12, 45);
            dataGridView4.Margin = new Padding(3, 2, 3, 2);
            dataGridView4.Name = "dataGridView4";
            dataGridView4.RowHeadersWidth = 51;
            dataGridView4.Size = new Size(816, 203);
            dataGridView4.TabIndex = 3;
            // 
            // dataGridViewTextBoxColumn9
            // 
            dataGridViewTextBoxColumn9.HeaderText = "ID";
            dataGridViewTextBoxColumn9.MinimumWidth = 6;
            dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            dataGridViewTextBoxColumn9.Width = 125;
            // 
            // dataGridViewTextBoxColumn10
            // 
            dataGridViewTextBoxColumn10.HeaderText = "Canal";
            dataGridViewTextBoxColumn10.MinimumWidth = 6;
            dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            dataGridViewTextBoxColumn10.Width = 125;
            // 
            // dataGridViewTextBoxColumn11
            // 
            dataGridViewTextBoxColumn11.HeaderText = "Operador";
            dataGridViewTextBoxColumn11.MinimumWidth = 6;
            dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            dataGridViewTextBoxColumn11.Width = 125;
            // 
            // dataGridViewTextBoxColumn12
            // 
            dataGridViewTextBoxColumn12.HeaderText = "payload";
            dataGridViewTextBoxColumn12.MinimumWidth = 6;
            dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            dataGridViewTextBoxColumn12.Width = 500;
            // 
            // tpColaEliminado
            // 
            tpColaEliminado.BackColor = Color.LavenderBlush;
            tpColaEliminado.Controls.Add(button10);
            tpColaEliminado.Controls.Add(dataGridView5);
            tpColaEliminado.Location = new Point(4, 24);
            tpColaEliminado.Margin = new Padding(3, 2, 3, 2);
            tpColaEliminado.Name = "tpColaEliminado";
            tpColaEliminado.Padding = new Padding(3, 2, 3, 2);
            tpColaEliminado.Size = new Size(840, 256);
            tpColaEliminado.TabIndex = 1;
            tpColaEliminado.Text = "Cola Eliminado.";
            // 
            // button10
            // 
            button10.BackColor = Color.DimGray;
            button10.FlatAppearance.BorderColor = Color.Silver;
            button10.FlatAppearance.BorderSize = 3;
            button10.Location = new Point(13, 16);
            button10.Margin = new Padding(3, 2, 3, 2);
            button10.Name = "button10";
            button10.Size = new Size(227, 22);
            button10.TabIndex = 5;
            button10.Text = "Mostrar Cola Eliminado";
            button10.UseVisualStyleBackColor = false;
            button10.Click += button10_Click;
            // 
            // dataGridView5
            // 
            dataGridView5.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView5.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn13, dataGridViewTextBoxColumn14, dataGridViewTextBoxColumn15, dataGridViewTextBoxColumn16 });
            dataGridView5.Location = new Point(13, 45);
            dataGridView5.Margin = new Padding(3, 2, 3, 2);
            dataGridView5.Name = "dataGridView5";
            dataGridView5.RowHeadersWidth = 51;
            dataGridView5.Size = new Size(816, 203);
            dataGridView5.TabIndex = 3;
            // 
            // dataGridViewTextBoxColumn13
            // 
            dataGridViewTextBoxColumn13.HeaderText = "ID";
            dataGridViewTextBoxColumn13.MinimumWidth = 6;
            dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
            dataGridViewTextBoxColumn13.Width = 125;
            // 
            // dataGridViewTextBoxColumn14
            // 
            dataGridViewTextBoxColumn14.HeaderText = "Canal";
            dataGridViewTextBoxColumn14.MinimumWidth = 6;
            dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14";
            dataGridViewTextBoxColumn14.Width = 125;
            // 
            // dataGridViewTextBoxColumn15
            // 
            dataGridViewTextBoxColumn15.HeaderText = "Operador";
            dataGridViewTextBoxColumn15.MinimumWidth = 6;
            dataGridViewTextBoxColumn15.Name = "dataGridViewTextBoxColumn15";
            dataGridViewTextBoxColumn15.Width = 125;
            // 
            // dataGridViewTextBoxColumn16
            // 
            dataGridViewTextBoxColumn16.HeaderText = "payload";
            dataGridViewTextBoxColumn16.MinimumWidth = 6;
            dataGridViewTextBoxColumn16.Name = "dataGridViewTextBoxColumn16";
            dataGridViewTextBoxColumn16.Width = 500;
            // 
            // btnIrFase4
            // 
            btnIrFase4.BackColor = Color.DarkOrchid;
            btnIrFase4.Enabled = false;
            btnIrFase4.FlatStyle = FlatStyle.Popup;
            btnIrFase4.Font = new Font("Segoe UI Black", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIrFase4.ForeColor = Color.Gold;
            btnIrFase4.Location = new Point(703, 375);
            btnIrFase4.Margin = new Padding(3, 2, 3, 2);
            btnIrFase4.Name = "btnIrFase4";
            btnIrFase4.Size = new Size(154, 34);
            btnIrFase4.TabIndex = 1;
            btnIrFase4.Text = "Siguiente (Fase 4)";
            btnIrFase4.UseVisualStyleBackColor = true;
            btnIrFase4.Click += btnIrFase4_Click;
            // 
            // lblTituloFase3
            // 
            lblTituloFase3.BackColor = Color.DarkOrchid;
            lblTituloFase3.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloFase3.ForeColor = SystemColors.ButtonFace;
            lblTituloFase3.Location = new Point(267, 7);
            lblTituloFase3.Name = "lblTituloFase3";
            lblTituloFase3.Size = new Size(337, 42);
            lblTituloFase3.TabIndex = 0;
            lblTituloFase3.Text = "FASE 3. Round Robin Simulator";
            lblTituloFase3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelFase4
            // 
            panelFase4.BackColor = Color.Black;
            panelFase4.Controls.Add(pnlColaEliminadoVistaPrevia);
            panelFase4.Controls.Add(btnIrFase5);
            panelFase4.Controls.Add(lblTituloFase4);
            panelFase4.Location = new Point(0, -1);
            panelFase4.Margin = new Padding(3, 2, 3, 2);
            panelFase4.Name = "panelFase4";
            panelFase4.Size = new Size(870, 424);
            panelFase4.TabIndex = 8;
            // 
            // pnlColaEliminadoVistaPrevia
            // 
            pnlColaEliminadoVistaPrevia.BackColor = Color.LavenderBlush;
            pnlColaEliminadoVistaPrevia.Controls.Add(lblPnlColaEliminado);
            pnlColaEliminadoVistaPrevia.Controls.Add(btnDestruirColaEliminado);
            pnlColaEliminadoVistaPrevia.Controls.Add(dgvVerColaEliminado);
            pnlColaEliminadoVistaPrevia.Location = new Point(10, 62);
            pnlColaEliminadoVistaPrevia.Margin = new Padding(3, 2, 3, 2);
            pnlColaEliminadoVistaPrevia.Name = "pnlColaEliminadoVistaPrevia";
            pnlColaEliminadoVistaPrevia.Size = new Size(847, 302);
            pnlColaEliminadoVistaPrevia.TabIndex = 2;
            // 
            // lblPnlColaEliminado
            // 
            lblPnlColaEliminado.AutoSize = true;
            lblPnlColaEliminado.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPnlColaEliminado.ForeColor = Color.Navy;
            lblPnlColaEliminado.Location = new Point(17, 16);
            lblPnlColaEliminado.Name = "lblPnlColaEliminado";
            lblPnlColaEliminado.Size = new Size(227, 21);
            lblPnlColaEliminado.TabIndex = 7;
            lblPnlColaEliminado.Text = "Registros de: Cola Eliminado";
            // 
            // btnDestruirColaEliminado
            // 
            btnDestruirColaEliminado.BackColor = Color.Red;
            btnDestruirColaEliminado.FlatStyle = FlatStyle.Popup;
            btnDestruirColaEliminado.Font = new Font("Segoe UI Black", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDestruirColaEliminado.ForeColor = Color.Gold;
            btnDestruirColaEliminado.Location = new Point(324, 258);
            btnDestruirColaEliminado.Margin = new Padding(3, 2, 3, 2);
            btnDestruirColaEliminado.Name = "btnDestruirColaEliminado";
            btnDestruirColaEliminado.Size = new Size(199, 35);
            btnDestruirColaEliminado.TabIndex = 6;
            btnDestruirColaEliminado.Text = "DESTRUIR COLA";
            btnDestruirColaEliminado.UseVisualStyleBackColor = false;
            btnDestruirColaEliminado.Click += btnDestruirColaEliminado_Click;
            // 
            // dgvVerColaEliminado
            // 
            dgvVerColaEliminado.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVerColaEliminado.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn17, dataGridViewTextBoxColumn18, dataGridViewTextBoxColumn19, dataGridViewTextBoxColumn20 });
            dgvVerColaEliminado.Location = new Point(16, 46);
            dgvVerColaEliminado.Margin = new Padding(3, 2, 3, 2);
            dgvVerColaEliminado.Name = "dgvVerColaEliminado";
            dgvVerColaEliminado.RowHeadersWidth = 51;
            dgvVerColaEliminado.Size = new Size(816, 205);
            dgvVerColaEliminado.TabIndex = 5;
            // 
            // dataGridViewTextBoxColumn17
            // 
            dataGridViewTextBoxColumn17.HeaderText = "ID";
            dataGridViewTextBoxColumn17.MinimumWidth = 6;
            dataGridViewTextBoxColumn17.Name = "dataGridViewTextBoxColumn17";
            dataGridViewTextBoxColumn17.Width = 125;
            // 
            // dataGridViewTextBoxColumn18
            // 
            dataGridViewTextBoxColumn18.HeaderText = "Canal";
            dataGridViewTextBoxColumn18.MinimumWidth = 6;
            dataGridViewTextBoxColumn18.Name = "dataGridViewTextBoxColumn18";
            dataGridViewTextBoxColumn18.Width = 125;
            // 
            // dataGridViewTextBoxColumn19
            // 
            dataGridViewTextBoxColumn19.HeaderText = "Operador";
            dataGridViewTextBoxColumn19.MinimumWidth = 6;
            dataGridViewTextBoxColumn19.Name = "dataGridViewTextBoxColumn19";
            dataGridViewTextBoxColumn19.Width = 125;
            // 
            // dataGridViewTextBoxColumn20
            // 
            dataGridViewTextBoxColumn20.HeaderText = "payload";
            dataGridViewTextBoxColumn20.MinimumWidth = 6;
            dataGridViewTextBoxColumn20.Name = "dataGridViewTextBoxColumn20";
            dataGridViewTextBoxColumn20.Width = 500;
            // 
            // btnIrFase5
            // 
            btnIrFase5.BackColor = Color.DarkOrchid;
            btnIrFase5.Enabled = false;
            btnIrFase5.FlatStyle = FlatStyle.Popup;
            btnIrFase5.Font = new Font("Segoe UI Black", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIrFase5.ForeColor = Color.Gold;
            btnIrFase5.Location = new Point(707, 376);
            btnIrFase5.Margin = new Padding(3, 2, 3, 2);
            btnIrFase5.Name = "btnIrFase5";
            btnIrFase5.Size = new Size(150, 37);
            btnIrFase5.TabIndex = 1;
            btnIrFase5.Text = "Siguiente (Fase 5)";
            btnIrFase5.UseVisualStyleBackColor = true;
            btnIrFase5.Click += btnIrFase5_Click;
            // 
            // lblTituloFase4
            // 
            lblTituloFase4.BackColor = Color.DarkOrchid;
            lblTituloFase4.FlatStyle = FlatStyle.Popup;
            lblTituloFase4.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloFase4.ForeColor = SystemColors.ButtonHighlight;
            lblTituloFase4.Location = new Point(306, 8);
            lblTituloFase4.Name = "lblTituloFase4";
            lblTituloFase4.Size = new Size(259, 41);
            lblTituloFase4.TabIndex = 0;
            lblTituloFase4.Text = "FASE 4. Destroyer.";
            lblTituloFase4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelFase5
            // 
            panelFase5.BackColor = Color.Black;
            panelFase5.Controls.Add(btnCrearPaginasCarrusel);
            panelFase5.Controls.Add(btnIrAlCarrusel);
            panelFase5.Controls.Add(lblTituloFase5);
            panelFase5.Location = new Point(0, -3);
            panelFase5.Margin = new Padding(3, 2, 3, 2);
            panelFase5.Name = "panelFase5";
            panelFase5.Size = new Size(870, 426);
            panelFase5.TabIndex = 9;
            panelFase5.Visible = false;
            // 
            // btnCrearPaginasCarrusel
            // 
            btnCrearPaginasCarrusel.BackColor = Color.ForestGreen;
            btnCrearPaginasCarrusel.FlatStyle = FlatStyle.Popup;
            btnCrearPaginasCarrusel.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCrearPaginasCarrusel.ForeColor = Color.Yellow;
            btnCrearPaginasCarrusel.Location = new Point(239, 154);
            btnCrearPaginasCarrusel.Margin = new Padding(3, 2, 3, 2);
            btnCrearPaginasCarrusel.Name = "btnCrearPaginasCarrusel";
            btnCrearPaginasCarrusel.Size = new Size(402, 107);
            btnCrearPaginasCarrusel.TabIndex = 0;
            btnCrearPaginasCarrusel.Text = "Crear Historia";
            btnCrearPaginasCarrusel.UseVisualStyleBackColor = false;
            btnCrearPaginasCarrusel.Click += button12_Click;
            // 
            // btnIrAlCarrusel
            // 
            btnIrAlCarrusel.BackColor = Color.DarkOrchid;
            btnIrAlCarrusel.Enabled = false;
            btnIrAlCarrusel.FlatStyle = FlatStyle.Popup;
            btnIrAlCarrusel.Font = new Font("Segoe UI Black", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIrAlCarrusel.ForeColor = Color.Gold;
            btnIrAlCarrusel.Location = new Point(703, 371);
            btnIrAlCarrusel.Margin = new Padding(3, 2, 3, 2);
            btnIrAlCarrusel.Name = "btnIrAlCarrusel";
            btnIrAlCarrusel.Size = new Size(155, 40);
            btnIrAlCarrusel.TabIndex = 1;
            btnIrAlCarrusel.Text = "Ir al carrusel...";
            btnIrAlCarrusel.UseVisualStyleBackColor = true;
            btnIrAlCarrusel.Click += btnIrAlCarrusel_Click;
            // 
            // lblTituloFase5
            // 
            lblTituloFase5.BackColor = Color.DarkOrchid;
            lblTituloFase5.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloFase5.ForeColor = Color.White;
            lblTituloFase5.Location = new Point(265, 13);
            lblTituloFase5.Name = "lblTituloFase5";
            lblTituloFase5.Size = new Size(342, 45);
            lblTituloFase5.TabIndex = 0;
            lblTituloFase5.Text = "FASE 5. Story Builder.";
            lblTituloFase5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelFase6
            // 
            panelFase6.BackColor = Color.Black;
            panelFase6.Controls.Add(panel2);
            panelFase6.Controls.Add(lblTituloFase6);
            panelFase6.Location = new Point(0, -1);
            panelFase6.Margin = new Padding(3, 2, 3, 2);
            panelFase6.Name = "panelFase6";
            panelFase6.Size = new Size(870, 424);
            panelFase6.TabIndex = 10;
            panelFase6.Visible = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Silver;
            panel2.Controls.Add(lblDescripcionPaginaActual);
            panel2.Controls.Add(button15);
            panel2.Controls.Add(btnVerPaginaSiguiente);
            panel2.Controls.Add(btnVerPaginaAnterior);
            panel2.Controls.Add(picImagenPaginaActual);
            panel2.Location = new Point(10, 58);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(850, 314);
            panel2.TabIndex = 1;
            // 
            // lblDescripcionPaginaActual
            // 
            lblDescripcionPaginaActual.Location = new Point(48, 245);
            lblDescripcionPaginaActual.Name = "lblDescripcionPaginaActual";
            lblDescripcionPaginaActual.Size = new Size(749, 19);
            lblDescripcionPaginaActual.TabIndex = 4;
            lblDescripcionPaginaActual.Text = "label10";
            // 
            // button15
            // 
            button15.Location = new Point(391, 280);
            button15.Margin = new Padding(3, 2, 3, 2);
            button15.Name = "button15";
            button15.Size = new Size(82, 22);
            button15.TabIndex = 3;
            button15.Text = "button15";
            button15.UseVisualStyleBackColor = true;
            button15.Click += button15_Click;
            // 
            // btnVerPaginaSiguiente
            // 
            btnVerPaginaSiguiente.Location = new Point(715, 284);
            btnVerPaginaSiguiente.Margin = new Padding(3, 2, 3, 2);
            btnVerPaginaSiguiente.Name = "btnVerPaginaSiguiente";
            btnVerPaginaSiguiente.Size = new Size(82, 22);
            btnVerPaginaSiguiente.TabIndex = 2;
            btnVerPaginaSiguiente.Text = "button14";
            btnVerPaginaSiguiente.UseVisualStyleBackColor = true;
            btnVerPaginaSiguiente.Click += button14_Click;
            // 
            // btnVerPaginaAnterior
            // 
            btnVerPaginaAnterior.Location = new Point(48, 280);
            btnVerPaginaAnterior.Margin = new Padding(3, 2, 3, 2);
            btnVerPaginaAnterior.Name = "btnVerPaginaAnterior";
            btnVerPaginaAnterior.Size = new Size(82, 22);
            btnVerPaginaAnterior.TabIndex = 1;
            btnVerPaginaAnterior.Text = "button13";
            btnVerPaginaAnterior.UseVisualStyleBackColor = true;
            btnVerPaginaAnterior.Click += button13_Click;
            // 
            // picImagenPaginaActual
            // 
            picImagenPaginaActual.Location = new Point(48, 20);
            picImagenPaginaActual.Margin = new Padding(3, 2, 3, 2);
            picImagenPaginaActual.Name = "picImagenPaginaActual";
            picImagenPaginaActual.Size = new Size(749, 208);
            picImagenPaginaActual.TabIndex = 0;
            picImagenPaginaActual.TabStop = false;
            // 
            // lblTituloFase6
            // 
            lblTituloFase6.BackColor = Color.DarkOrchid;
            lblTituloFase6.FlatStyle = FlatStyle.Popup;
            lblTituloFase6.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTituloFase6.ForeColor = Color.White;
            lblTituloFase6.Location = new Point(297, 4);
            lblTituloFase6.Name = "lblTituloFase6";
            lblTituloFase6.Size = new Size(274, 46);
            lblTituloFase6.TabIndex = 0;
            lblTituloFase6.Text = "FASE 6. Carousel.";
            lblTituloFase6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FormInicio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(874, 431);
            Controls.Add(panelInicio);
            Controls.Add(panelFase1);
            Controls.Add(panelFase2);
            Controls.Add(panelFase3);
            Controls.Add(panelFase4);
            Controls.Add(panelFase5);
            Controls.Add(panelFase6);
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            MaximumSize = new Size(890, 470);
            MinimumSize = new Size(890, 470);
            Name = "FormInicio";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Decodificador Archivos Leónidas";
            VisibleChanged += FormInicio_VisibleChanged;
            panelInicio.ResumeLayout(false);
            panelFase1.ResumeLayout(false);
            panelFase2.ResumeLayout(false);
            tbc3Canales.ResumeLayout(false);
            tpCanal1.ResumeLayout(false);
            tpCanal1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVerCanal1).EndInit();
            tpCanal2.ResumeLayout(false);
            tpCanal2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVerCanal2).EndInit();
            tpCanal3.ResumeLayout(false);
            tpCanal3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVerCanal3).EndInit();
            ((System.ComponentModel.ISupportInitialize)registroBindingSource).EndInit();
            panelFase3.ResumeLayout(false);
            tbcGuardadoYEliminado.ResumeLayout(false);
            tpColaGuardado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView4).EndInit();
            tpColaEliminado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView5).EndInit();
            panelFase4.ResumeLayout(false);
            pnlColaEliminadoVistaPrevia.ResumeLayout(false);
            pnlColaEliminadoVistaPrevia.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVerColaEliminado).EndInit();
            panelFase5.ResumeLayout(false);
            panelFase6.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picImagenPaginaActual).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelFase2;
        private Label lblNombres;
        private Label lblBienvenida;

        private Panel panelInicio;

        private Button btnComenzar;
        private Panel panelFase1;
        private Label lblTituloFase1;
        private Button btnIrFase2;
        private RichTextBox rtbTransmisionesVistaPrevia;
        private Button btnCargarArchivo;
        private Label lblTituloFase2;
        private TabControl tbc3Canales;
        private TabPage tpCanal1;
        private TabPage tpCanal2;
        private TabPage tpCanal3;
        private BindingSource registroBindingSource;
        private Label lblTpCanal1;
        private Label lblTpCanal2;
        private Label lblTpCanal3;
        private Button btnIrFase3;
        private Panel panelFase3;
        private Label lblTituloFase3;
        private Button btnIrFase4;
        private Panel panelFase4;
        private Label lblTituloFase4;
        private Button btnIrFase5;
        private Panel panelFase5;
        private Label lblTituloFase5;
        private Button btnIrAlCarrusel;
        private Panel panelFase6;
        private Label lblTituloFase6;
        private Button btnExtraerDatosHaciaCanales;
        private DataGridView dgvVerCanal1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridView dgvVerCanal2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridView dgvVerCanal3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private TabControl tbcGuardadoYEliminado;
        private TabPage tpColaGuardado;
        private TabPage tpColaEliminado;
        private DataGridView dataGridView4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        private Button button9;
        private Button button10;
        private DataGridView dataGridView5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn15;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn16;
        private Panel pnlColaEliminadoVistaPrevia;
        private DataGridView dgvVerColaEliminado;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn17;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn18;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn19;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn20;
        private Button btnDestruirColaEliminado;
        private Button btnCrearPaginasCarrusel;
        private Panel panel2;
        private Button button15;
        private Button btnVerPaginaSiguiente;
        private Button btnVerPaginaAnterior;
        private PictureBox picImagenPaginaActual;
        private Label lblDescripcionPaginaActual;
        private Label lblPnlColaEliminado;
    }
}