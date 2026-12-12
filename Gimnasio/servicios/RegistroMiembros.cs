using System;

using System.Collections;
using System.Collections.Generic;

public class RegistroMiembros : IEnumerable<Miembro>
{
    private readonly List<Miembro> _miembros = new();

    public event EventHandler<EntradaRechazadaEventArgs>? EntradaRechazada;

    public void Agregar(Miembro miembro) => _miembros.Add(miembro);

    public IEnumerator<Miembro> GetEnumerator() => _miembros.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public void RegistrarEntrada(Miembro miembro)
    {

        if (miembro.EstaVencida)
        {
            EntradaRechazada?.Invoke(this, new EntradaRechazadaEventArgs(miembro));
            throw new SuscripcionVencidaException($"La suscripción de {miembro.Nombre} está vencida.");
        }
   
    }

    public List<Miembro> BuscarPorNombre(string texto)
    {
        var resultado = new List<Miembro>();
        foreach (var miembro in _miembros)
        {
            if (miembro.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase))
                resultado.Add(miembro);
        }
        return resultado;

    }

    public Dictionary<TipoPlan, int> ContarPorPlan()
    {
        var conteo = new Dictionary<TipoPlan, int>();
        foreach (var miembro in _miembros)
        {
            conteo.TryGetValue(miembro.Plan, out int actual);
            conteo[miembro.Plan] = actual + 1;
        }
        return conteo;
    }
}


  