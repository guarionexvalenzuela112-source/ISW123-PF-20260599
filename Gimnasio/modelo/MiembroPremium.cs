using System;


public class MiembroPremium : Miembro
{

    private const decimal PrecioMensual = 3200m;
    public MiembroPremium (string nombre, int edad, DateTime fechaInscripcion, TipoPlan plan) : base(nombre, edad, fechaInscripcion, plan)
    {
    }


    public override decimal CalcularCuota(TipoPlan plan) => CalcularTotal(PrecioMensual, plan);
    
    public int DiasEntrenadorPorSemana=>5;

    public int ClasesPorSemana=>2;
   

}

