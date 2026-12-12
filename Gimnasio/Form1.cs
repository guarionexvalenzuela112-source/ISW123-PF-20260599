using System.Globalization;
using System.Text;
using System.Threading;

namespace Gimnasio

{
    public partial class Form1 : Form
    {
        private readonly RegistroMiembros _registro = new();
        private CancellationTokenSource? _cts;
        private readonly Repositorio<Pago> _pagos = new();   
        private readonly RegistroAvisos _avisos;
        private readonly GimnasioDb _db = new();
        public Form1()
        {
            InitializeComponent();
            cmbPlan.DataSource = Enum.GetValues(typeof(TipoPlan));
            cmbTipo.Items.AddRange(new object[] { "Regular", "Premium" });
            cmbTipo.SelectedIndex = 0;
            _avisos = new RegistroAvisos(_registro);
            _registro.EntradaRechazada += MostrarAvisoEnPantalla;
            CargarDesdeBd();
        }
        private void CargarDesdeBd()
        {
            foreach (var f in _db.Listar())
            {
                var plan = Enum.Parse<TipoPlan>(f.Plan);
                Miembro m = f.Tipo == "Premium"
                    ? new MiembroPremium(f.Nombre, f.Edad, f.FechaInscripcion, plan)
                    : new MiembroRegular(f.Nombre, f.Edad, f.FechaInscripcion, plan);
                m.Id = f.Id;
                _registro.Agregar(m);
            }
            MostrarMiembros();
        }

        private void MostrarAvisoEnPantalla(object? sender, EntradaRechazadaEventArgs e)
            => lblAviso.Text = $"Aviso: entrada rechazada para {e.MiembroRechazado.Nombre}";

        private void btnEntrada_Click(object sender, EventArgs e)
        {
            if (lstMiembros.SelectedItem is not Miembro miembro)
            {
                MessageBox.Show("Selecciona un miembro de la lista.");
                return;
            }
            try
            {
                _registro.RegistrarEntrada(miembro);
                _db.RegistrarEntrada(miembro.Id, true);
                MessageBox.Show($"Entrada registrada: {miembro.Nombre}");
            }
            catch (SuscripcionVencidaException ex)
            {
                _db.RegistrarEntrada(miembro.Id, false);
                MessageBox.Show(ex.Message, "Suscripción vencida");
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void MostrarMiembros()
        {
            lstMiembros.Items.Clear();
            foreach (var miembro in _registro)
                lstMiembros.Items.Add(miembro);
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
                miembro.Id = _db.GuardarMiembro(miembro.Nombre, miembro.Edad, miembro.FechaInscripcion,
                                                miembro.Plan.ToString(), cmbTipo.Text);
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

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            lstMiembros.Items.Clear();
            foreach (var miembro in _registro.BuscarPorNombre(txtBuscar.Text))
                lstMiembros.Items.Add(miembro);
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            var sb = new StringBuilder(Reportes.Generar(_registro));
            sb.AppendLine();
            sb.AppendLine("Miembros por plan:");
            foreach (var par in _registro.ContarPorPlan())
                sb.AppendLine($"{par.Key}: {par.Value}");
            MessageBox.Show(sb.ToString());
        }

        private async void btnCuotas_Click(object sender, EventArgs e)
        {
            _cts = new CancellationTokenSource();
            var progreso = new Progress<int>(valor => barra.Value = valor);
            btnCuotas.Enabled = false;
            try
            {
                var total = await new ProcesadorCuotas().ProcesarCuotasAsync(new List<Miembro>(_registro), progreso, _cts.Token);
                lblTotal.Text = $"Total de cuotas: {total.ToString("C", new CultureInfo("es-DO"))}";
            }
            catch (OperationCanceledException)
            {
                lblTotal.Text = "Cálculo cancelado.";
            }
            finally
            {
                btnCuotas.Enabled = true;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e) => _cts?.Cancel();

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void btnPago_Click(object sender, EventArgs e)
        {
          
            if (lstMiembros.SelectedItem is not Miembro miembro)
            {
                MessageBox.Show("Selecciona un miembro de la lista.");
                return;
            }

            var pago = new Pago(miembro.Nombre, miembro.CalcularCuota(miembro.Plan), DateTime.Today, miembro.Plan);
            _pagos.Poner(pago);
            _db.RegistrarPago(miembro.Id, pago.Monto, DateTime.Today, miembro.Plan.ToString());

            var grandes = _pagos.Buscar(p => p.Monto > 5000m);
            lblPagos.Text = $"Pagos registrados: {_pagos.Cantidad}. Mayores a RD$5,000: {grandes.Count}";
            MessageBox.Show($"Pagos registrados: {_pagos.Cantidad}. Mayores a RD$5,000: {grandes.Count}", "Pagos");
        }
    }


}
