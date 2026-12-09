using System;

using System.Collections;
using System.Collections.Generic;

public class RegistroMiembros : IEnumerable<Miembro>
{
    private readonly List<Miembro> _miembros = new();

    public void Agregar(Miembro miembro) => _miembros.Add(miembro);

    public IEnumerator<Miembro> GetEnumerator() => _miembros.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    public void RegistrarEntrada(Miembro miembro)
    {
        if (miembro.EstaVencida)
            throw new SuscripcionVencidaException($"La suscripción de {miembro.Nombre} está vencida.");
    }
}