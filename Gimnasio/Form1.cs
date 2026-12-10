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
            var pagos = new Repositorio<Pago>();
            pagos.Poner(new Pago("ana", 1500m, DateTime.Today, TipoPlan.Mensual));
            pagos.Poner(new Pago("juan", 3200m, DateTime.Today, TipoPlan.Trimestral));

            var grandes = pagos.Buscar(pago => pago.Monto > 2000m);
            MessageBox.Show($"Pagos de más de 2,000: {grandes.Count}");
        }
    }
}
