using System;
public abstract class Miembro

{
    private string _nombre;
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
    public int Edad
    {
        get => _edad;
        set
        {
            if (value < 12 || value > 80)
                throw new ArgumentOutOfRangeException(nameof(value), "la edad debe de estar entre 12 y 80.");
            _edad = value;
        }
    }

    private DateTime _fechaInscripcion;
    public DateTime FechaInscripcion
    {
        get => _fechaInscripcion;
        set
        {
            if (value.Date > DateTime.Today )
                throw new ArgumentOutOfRangeException(nameof(value), "la fecha de inscripción no puede ser en el futuro.");
            _fechaInscripcion = value;
        }
    }

    public abstract decimal CalcularCuota(TipoPlan plan);


}