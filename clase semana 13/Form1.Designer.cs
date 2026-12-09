namespace clase_semana_13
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
            txtBuscar = new TextBox();
            label1 = new Label();
            btnBuscar = new Button();
            this.btnAprobado = new Button();
            btnReprobados = new Button();
            btnMejor = new Button();
            btnPromedio = new Button();
            btnOrdenar = new Button();
            btnFiltro = new Label();
            lstEstudiantes = new ListBox();
            cmbFiltro = new ComboBox();
            lblInfo = new Label();
            SuspendLayout();
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(126, 45);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(284, 27);
            txtBuscar.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 51);
            label1.Name = "label1";
            label1.Size = new Size(52, 20);
            label1.TabIndex = 1;
            label1.Text = "Buscar";
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(54, 133);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 29);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            // 
            // btnAprobado
            // 
            this.btnAprobado.Location = new Point(55, 315);
            this.btnAprobado.Name = "btnAprobado";
            this.btnAprobado.Size = new Size(94, 29);
            this.btnAprobado.TabIndex = 4;
            this.btnAprobado.Text = "Aprobados";
            this.btnAprobado.UseVisualStyleBackColor = true;
            // 
            // btnReprobados
            // 
            btnReprobados.Location = new Point(163, 315);
            btnReprobados.Name = "btnReprobados";
            btnReprobados.Size = new Size(94, 29);
            btnReprobados.TabIndex = 5;
            btnReprobados.Text = "Reprobados ";
            btnReprobados.UseVisualStyleBackColor = true;
            // 
            // btnMejor
            // 
            btnMejor.Location = new Point(55, 449);
            btnMejor.Name = "btnMejor";
            btnMejor.Size = new Size(94, 29);
            btnMejor.TabIndex = 6;
            btnMejor.Text = "Mejor Nota";
            btnMejor.UseVisualStyleBackColor = true;
            btnMejor.Click += button4_Click;
            // 
            // btnPromedio
            // 
            btnPromedio.Location = new Point(163, 377);
            btnPromedio.Name = "btnPromedio";
            btnPromedio.Size = new Size(94, 29);
            btnPromedio.TabIndex = 7;
            btnPromedio.Text = "Promedio";
            btnPromedio.UseVisualStyleBackColor = true;
            // 
            // btnOrdenar
            // 
            btnOrdenar.Location = new Point(55, 377);
            btnOrdenar.Name = "btnOrdenar";
            btnOrdenar.Size = new Size(94, 29);
            btnOrdenar.TabIndex = 8;
            btnOrdenar.Text = "Ordenar";
            btnOrdenar.UseVisualStyleBackColor = true;
            // 
            // btnFiltro
            // 
            btnFiltro.AutoSize = true;
            btnFiltro.Location = new Point(45, 216);
            btnFiltro.Name = "btnFiltro";
            btnFiltro.Size = new Size(43, 20);
            btnFiltro.TabIndex = 9;
            btnFiltro.Text = "Filtro";
            // 
            // lstEstudiantes
            // 
            lstEstudiantes.FormattingEnabled = true;
            lstEstudiantes.Location = new Point(452, 59);
            lstEstudiantes.Name = "lstEstudiantes";
            lstEstudiantes.Size = new Size(555, 184);
            lstEstudiantes.TabIndex = 10;
            // 
            // cmbFiltro
            // 
            cmbFiltro.FormattingEnabled = true;
            cmbFiltro.Location = new Point(148, 216);
            cmbFiltro.Name = "cmbFiltro";
            cmbFiltro.Size = new Size(237, 28);
            cmbFiltro.TabIndex = 11;
            // 
            // lblInfo
            // 
            lblInfo.AutoSize = true;
            lblInfo.Location = new Point(450, 276);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(0, 20);
            lblInfo.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1059, 550);
            Controls.Add(lblInfo);
            Controls.Add(cmbFiltro);
            Controls.Add(lstEstudiantes);
            Controls.Add(btnFiltro);
            Controls.Add(btnOrdenar);
            Controls.Add(btnPromedio);
            Controls.Add(btnMejor);
            Controls.Add(btnReprobados);
            Controls.Add(this.btnAprobado);
            Controls.Add(btnBuscar);
            Controls.Add(label1);
            Controls.Add(txtBuscar);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBuscar;
        private Label label1;
        private Button btnBuscar;
        private TextBox textBox2;
        private Button button2;
        private Button btnReprobados;
        private Button btnMejor;
        private Button btnPromedio;
        private Button btnOrdenar;
        private Label btnFiltro;
        private ListBox lstEstudiantes;
        private ComboBox cmbFiltro;
        private Label lblInfo;
    }
}
