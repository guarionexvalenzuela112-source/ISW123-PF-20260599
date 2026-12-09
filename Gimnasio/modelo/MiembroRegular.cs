using System;

    public class MiembroRegular : Miembro
    {

        private const decimal PrecioMensual = 1500m;
        public MiembroRegular(string nombre, int edad, DateTime fechaInscripcion, TipoPlan plan) : base(nombre, edad, fechaInscripcion, plan)
        {
        }

    public override decimal CalcularCuota(TipoPlan plan) => CalcularTotal(PrecioMensual, plan);

    public bool EntrenadorVigente => DateTime.Today <= FechaInscripcion.AddMonths(1);




}
 

