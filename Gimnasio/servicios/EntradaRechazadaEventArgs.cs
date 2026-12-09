using System;

public class EntradaRechazadaEventArgs : EventArgs
{
    public  Miembro MiembroRechazado { get; }

    public EntradaRechazadaEventArgs( Miembro miembro) => MiembroRechazado = miembro;


}