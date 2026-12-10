using System;

[AttributeUsage(AttributeTargets.Property)]
public class ColumnaAttribute : Attribute
{
    public string Titulo { get; }
    public ColumnaAttribute(string titulo) => Titulo = titulo;
    
}