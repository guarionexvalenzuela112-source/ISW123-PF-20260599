namespace Gimnasio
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
            txtNombre = new TextBox();
            numEdad = new NumericUpDown();
            dtpInscripcion = new DateTimePicker();
            cmbPlan = new ComboBox();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            btnAgregar = new Button();
            lstMiembros = new ListBox();
            txtBuscar = new TextBox();
            lblNombre = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            cmbTipo = new ComboBox();
            label1 = new Label();
            btnEntrada = new Button();
            lblAviso = new Label();
            btnReporte = new Button();
            barra = new ProgressBar();
            btnCancelar = new Button();
            btnCuotas = new Button();
            lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)numEdad).BeginInit();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(137, 21);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 27);
            txtNombre.TabIndex = 0;
            // 
            // numEdad
            // 
            numEdad.Location = new Point(137, 75);
            numEdad.Name = "numEdad";
            numEdad.Size = new Size(150, 27);
            numEdad.TabIndex = 1;
            // 
            // dtpInscripcion
            // 
            dtpInscripcion.Location = new Point(137, 139);
            dtpInscripcion.Name = "dtpInscripcion";
            dtpInscripcion.Size = new Size(270, 27);
            dtpInscripcion.TabIndex = 2;
            // 
            // cmbPlan
            // 
            cmbPlan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPlan.FormattingEnabled = true;
            cmbPlan.Location = new Point(137, 189);
            cmbPlan.Name = "cmbPlan";
            cmbPlan.Size = new Size(151, 28);
            cmbPlan.TabIndex = 3;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(168, 288);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(94, 29);
            btnAgregar.TabIndex = 4;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // lstMiembros
            // 
            lstMiembros.FormattingEnabled = true;
            lstMiembros.Location = new Point(364, 12);
            lstMiembros.Name = "lstMiembros";
            lstMiembros.Size = new Size(374, 104);
            lstMiembros.TabIndex = 5;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(388, 190);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(125, 27);
            txtBuscar.TabIndex = 6;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(61, 31);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(64, 20);
            lblNombre.TabIndex = 7;
            lblNombre.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(61, 79);
            label2.Name = "label2";
            label2.Size = new Size(43, 20);
            label2.TabIndex = 8;
            label2.Text = "Edad";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(61, 144);
            label3.Name = "label3";
            label3.Size = new Size(47, 20);
            label3.TabIndex = 9;
            label3.Text = "Fecha";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(61, 192);
            label4.Name = "label4";
            label4.Size = new Size(37, 20);
            label4.TabIndex = 10;
            label4.Text = "Plan";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(315, 193);
            label5.Name = "label5";
            label5.Size = new Size(52, 20);
            label5.TabIndex = 11;
            label5.Text = "buscar";
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(137, 244);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(151, 28);
            cmbTipo.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 252);
            label1.Name = "label1";
            label1.Size = new Size(125, 20);
            label1.TabIndex = 13;
            label1.Text = "Tipo de Miembro";
            // 
            // btnEntrada
            // 
            btnEntrada.Location = new Point(303, 244);
            btnEntrada.Name = "btnEntrada";
            btnEntrada.Size = new Size(154, 29);
            btnEntrada.TabIndex = 14;
            btnEntrada.Text = "Registrar entrada";
            btnEntrada.UseVisualStyleBackColor = true;
            btnEntrada.Click += btnEntrada_Click;
            // 
            // lblAviso
            // 
            lblAviso.AutoSize = true;
            lblAviso.Location = new Point(495, 244);
            lblAviso.Name = "lblAviso";
            lblAviso.Size = new Size(0, 20);
            lblAviso.TabIndex = 15;
            // 
            // btnReporte
            // 
            btnReporte.Location = new Point(561, 193);
            btnReporte.Name = "btnReporte";
            btnReporte.Size = new Size(94, 25);
            btnReporte.TabIndex = 16;
            btnReporte.Text = "Reporte";
            btnReporte.UseVisualStyleBackColor = true;
            btnReporte.Click += btnReporte_Click;
            // 
            // barra
            // 
            barra.Location = new Point(12, 339);
            barra.Name = "barra";
            barra.Size = new Size(250, 29);
            barra.TabIndex = 17;
            barra.Click += progressBar1_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(205, 397);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 30);
            btnCancelar.TabIndex = 18;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnCuotas
            // 
            btnCuotas.Location = new Point(12, 398);
            btnCuotas.Name = "btnCuotas";
            btnCuotas.Size = new Size(161, 29);
            btnCuotas.TabIndex = 19;
            btnCuotas.Text = "Calcular cuotas";
            btnCuotas.UseVisualStyleBackColor = true;
            btnCuotas.Click += btnCuotas_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(315, 348);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(0, 20);
            lblTotal.TabIndex = 20;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 558);
            Controls.Add(lblTotal);
            Controls.Add(btnCuotas);
            Controls.Add(btnCancelar);
            Controls.Add(barra);
            Controls.Add(btnReporte);
            Controls.Add(lblAviso);
            Controls.Add(btnEntrada);
            Controls.Add(label1);
            Controls.Add(cmbTipo);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblNombre);
            Controls.Add(txtBuscar);
            Controls.Add(lstMiembros);
            Controls.Add(btnAgregar);
            Controls.Add(cmbPlan);
            Controls.Add(dtpInscripcion);
            Controls.Add(numEdad);
            Controls.Add(txtNombre);
            Name = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numEdad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombre;
        private NumericUpDown numEdad;
        private DateTimePicker dtpInscripcion;
        private ComboBox cmbPlan;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Button btnAgregar;
        private ListBox lstMiembros;
        private TextBox txtBuscar;
        private Label lblNombre;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private ComboBox cmbTipo;
        private Label label1;
        private Button btnEntrada;
        private Label lblAviso;
        private Button btnReporte;
        private ProgressBar barra;
        private Button btnCancelar;
        private Button btnCuotas;
        private Label lblTotal;
    }
}
