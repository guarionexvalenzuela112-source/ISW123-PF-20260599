using System;
using System.Collections.Generic;

public class Repositorio<T>
{
    private readonly List<T> _elementos = new();

    public void Poner(T elemento) => _elementos.Add(elemento);

    public List<T> Buscar(Func<T, bool> criterio)
    {
        var resultado = new List<T>();
        foreach (var elemento in _elementos)
        {
            if (criterio(elemento))
                resultado.Add(elemento);
        }
        return resultado;
    }
}