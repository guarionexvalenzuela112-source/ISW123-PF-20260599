using System;
public abstract class Miembro : IVencible, IComparable<Miembro>
{
    private string _nombre;

    [Columna("Nombre del Miembro")]
    public string Nombre

    {
        get => _nombre;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre no puede estar vacío.", nameof(value));
            _nombre = value;
        }
    }

    private int _edad;
    [Columna("Edad del Miembro")]
    public int Edad
    {
        get => _edad;
        set
        {
            if (value < 12 || value > 80)
                throw new ArgumentOutOfRangeException(nameof(value), "-LA EDAD DEBE DE SER ENTRE 12 Y 80");
            _edad = value;
        } 
    }

    private DateTime _fechaInscripcion;
    [Columna("Fecha de Inscripción miembro")]
    public DateTime FechaInscripcion
    {
        get => _fechaInscripcion;
        set
        {
            if (value.Date > DateTime.Today)
                throw new ArgumentOutOfRangeException(nameof(value), "la fecha de inscripcion no puede ser en el futuro.");
            _fechaInscripcion = value;
        }
    }
    public TipoPlan Plan { get; set; }

    public long Id { get; set; }

    protected Miembro(string nombre, int edad, DateTime fechaInscripcion, TipoPlan plan)
    {
        Nombre = nombre;
        Edad = edad;
        FechaInscripcion = fechaInscripcion;
        Plan = plan;
    }


    public abstract decimal CalcularCuota(TipoPlan plan);

    protected decimal CalcularTotal(decimal precioMensual, TipoPlan plan) => plan switch
    {
        TipoPlan.Mensual => precioMensual,
        TipoPlan.Trimestral => precioMensual * 3 * 0.95m,
        TipoPlan.Anual => precioMensual * 12 * 0.90m,
        _ => throw new ArgumentOutOfRangeException(nameof(plan), "Tipo de plan no válido.")
    };

    public DateTime FechaVencimiento => FechaInscripcion.AddMonths(Plan.Meses());

    public bool EstaVencida => DateTime.Today > FechaVencimiento;

    public int CompareTo(Miembro otro) => FechaVencimiento.CompareTo(otro.FechaVencimiento);

    public override string ToString() => $"{Nombre} · {GetType().Name} · vence {FechaVencimiento:d}";
}
