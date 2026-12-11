namespace Gimnasio
{
    public partial class Form1 : Form
    {
        private readonly RegistroMiembros _registro = new();
        public Form1()
        {
            InitializeComponent();
            cmbPlan.DataSource = Enum.GetValues(typeof(TipoPlan));
            cmbTipo.Items.AddRange(new object[] { "Regular", "Premium" });
            cmbTipo.SelectedIndex = 0;
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            
        }
        private void MostrarMiembros()
        {
            lstMiembros.Items.Clear();
            foreach (var miembro in _registro)
                lstMiembros.Items.Add($"{miembro.Nombre} · {miembro.GetType().Name} · vence {miembro.FechaVencimiento:d}");
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                Miembro miembro = cmbTipo.Text switch
                {
                    "Regular" => new MiembroRegular(txtNombre.Text, (int)numEdad.Value, dtpInscripcion.Value, (TipoPlan)cmbPlan.SelectedItem),
                    "Premium" => new MiembroPremium(txtNombre.Text, (int)numEdad.Value, dtpInscripcion.Value, (TipoPlan)cmbPlan.SelectedItem),
                    _ => throw new InvalidOperationException("Tipo de miembro no válido.")
                };
                _registro.Agregar(miembro);
                MostrarMiembros();
            }
            catch (ArgumentOutOfRangeException ex)
            {
                MessageBox.Show(ex.Message, "Dato fuera de rango");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Dato inválido");
            }

        }
    }
}
