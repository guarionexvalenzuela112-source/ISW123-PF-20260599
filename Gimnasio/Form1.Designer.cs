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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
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
            btnReporte = new Button();
            barra = new ProgressBar();
            btnCuotas = new Button();
            btnEntrada = new Button();
            btnCancelar = new Button();
            lblTotal = new Label();
            btnPago = new Button();
            lblAviso = new Label();
            lblPagos = new Label();
            ((System.ComponentModel.ISupportInitialize)numEdad).BeginInit();
            SuspendLayout();
            // 
            // txtNombre
            // 
            resources.ApplyResources(txtNombre, "txtNombre");
            txtNombre.Name = "txtNombre";
            // 
            // numEdad
            // 
            resources.ApplyResources(numEdad, "numEdad");
            numEdad.Name = "numEdad";
            // 
            // dtpInscripcion
            // 
            resources.ApplyResources(dtpInscripcion, "dtpInscripcion");
            dtpInscripcion.Name = "dtpInscripcion";
            // 
            // cmbPlan
            // 
            resources.ApplyResources(cmbPlan, "cmbPlan");
            cmbPlan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPlan.FormattingEnabled = true;
            cmbPlan.Name = "cmbPlan";
            // 
            // btnAgregar
            // 
            resources.ApplyResources(btnAgregar, "btnAgregar");
            btnAgregar.Name = "btnAgregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // lstMiembros
            // 
            resources.ApplyResources(lstMiembros, "lstMiembros");
            lstMiembros.FormattingEnabled = true;
            lstMiembros.Name = "lstMiembros";
            // 
            // txtBuscar
            // 
            resources.ApplyResources(txtBuscar, "txtBuscar");
            txtBuscar.Name = "txtBuscar";
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // lblNombre
            // 
            resources.ApplyResources(lblNombre, "lblNombre");
            lblNombre.Name = "lblNombre";
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.Name = "label2";
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.Name = "label3";
            // 
            // label4
            // 
            resources.ApplyResources(label4, "label4");
            label4.Name = "label4";
            // 
            // label5
            // 
            resources.ApplyResources(label5, "label5");
            label5.Name = "label5";
            // 
            // cmbTipo
            // 
            resources.ApplyResources(cmbTipo, "cmbTipo");
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Name = "cmbTipo";
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.Name = "label1";
            // 
            // btnReporte
            // 
            resources.ApplyResources(btnReporte, "btnReporte");
            btnReporte.Name = "btnReporte";
            btnReporte.UseVisualStyleBackColor = true;
            btnReporte.Click += btnReporte_Click;
            // 
            // barra
            // 
            resources.ApplyResources(barra, "barra");
            barra.Name = "barra";
            barra.Click += progressBar1_Click;
            // 
            // btnCuotas
            // 
            resources.ApplyResources(btnCuotas, "btnCuotas");
            btnCuotas.Name = "btnCuotas";
            btnCuotas.UseVisualStyleBackColor = true;
            btnCuotas.Click += btnCuotas_Click;
            // 
            // btnEntrada
            // 
            resources.ApplyResources(btnEntrada, "btnEntrada");
            btnEntrada.Name = "btnEntrada";
            btnEntrada.UseVisualStyleBackColor = true;
            btnEntrada.Click += btnEntrada_Click;
            // 
            // btnCancelar
            // 
            resources.ApplyResources(btnCancelar, "btnCancelar");
            btnCancelar.Name = "btnCancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblTotal
            // 
            resources.ApplyResources(lblTotal, "lblTotal");
            lblTotal.Name = "lblTotal";
            // 
            // btnPago
            // 
            resources.ApplyResources(btnPago, "btnPago");
            btnPago.Name = "btnPago";
            btnPago.UseVisualStyleBackColor = true;
            btnPago.Click += btnPago_Click;
            // 
            // lblAviso
            // 
            resources.ApplyResources(lblAviso, "lblAviso");
            lblAviso.Name = "lblAviso";
            // 
            // lblPagos
            // 
            resources.ApplyResources(lblPagos, "lblPagos");
            lblPagos.Name = "lblPagos";
            // 
            // Form1
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblPagos);
            Controls.Add(lblAviso);
            Controls.Add(btnPago);
            Controls.Add(lblTotal);
            Controls.Add(btnCuotas);
            Controls.Add(btnCancelar);
            Controls.Add(barra);
            Controls.Add(btnReporte);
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
        private Button btnReporte;
        private ProgressBar barra;
        private Button btnCuotas;
        private Button btnEntrada;
        private Button btnCancelar;
        private Label lblTotal;
        private Button btnPago;
        private Label lblAviso;
        private Label lblPagos;
    }
}
