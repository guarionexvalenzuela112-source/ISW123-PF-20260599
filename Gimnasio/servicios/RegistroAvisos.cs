using System;
using System.Collections.Generic;

public class RegistroAvisos 
{
    private readonly List<string> _mensajes = new();
    public IReadOnlyList<string> Mensajes => _mensajes;

    public RegistroAvisos(RegistroMiembros registro)
    {

        registro.EntradaRechazada += AlRechazarEntrada;
         }

    private void AlRechazarEntrada(object? sender, EntradaRechazadaEventArgs e)
        => _mensajes.Add($"Entrada rechazada: la suscripción de {e.MiembroRechazado.Nombre} está vencida.");
}