namespace Gimnasio
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var registro = new RegistroMiembros();
            registro.Agregar(new MiembroRegular("_juan",   14, DateTime.Today.AddDays(-10), TipoPlan.Mensual));
            registro.Agregar(new MiembroPremium("_maria", 25, DateTime.Today.AddDays(-20), TipoPlan.Trimestral));
            MessageBox.Show(Reportes.Generar(registro)); 
        }
    }
}
