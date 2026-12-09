using System;

public class SuscripcionVencidaException : Exception
{
    public SuscripcionVencidaException(string mensaje) : base(mensaje)
    {
    }
}