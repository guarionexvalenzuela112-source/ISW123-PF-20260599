using System;

using System.Reflection;
using System.Text;
using System.Collections.Generic;
using System.Globalization;


public static class Reportes 
{
    public static string Encabezado<T>()
    {
        var sb = new StringBuilder();
        foreach (var propiedad in typeof(T).GetProperties())
        {
            var etiqueta = propiedad.GetCustomAttribute<ColumnaAttribute>();
            if (etiqueta != null)
                sb.Append(etiqueta.Titulo).Append(" | ");
        }
        return sb.ToString();

    }
public static string Generar<T>(IEnumerable<T> elementos)
    {
        var cultura = new CultureInfo("es-DO");
        var columnas = new List<PropertyInfo>();
        foreach (var p in typeof(T).GetProperties())
        {
            if (p.GetCustomAttribute<ColumnaAttribute>() != null)
                columnas.Add(p);
        }

        var sb = new StringBuilder();
        sb.AppendLine(Encabezado<T>());
        foreach (var elemento in elementos)
        {
            foreach (var columna in columnas)
                sb.Append(Convert.ToString(columna.GetValue(elemento), cultura)).Append(" | ");
            sb.AppendLine();
        }
        return sb.ToString();
    }
}

