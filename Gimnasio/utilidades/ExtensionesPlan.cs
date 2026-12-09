using System;

public static class ExtensionesPlan
{
    public static int Meses(this TipoPlan plan) => plan switch
    {
        TipoPlan.Mensual => 1,
        TipoPlan.Trimestral => 3,
        TipoPlan.Anual => 12,
        _ => throw new ArgumentOutOfRangeException(nameof(plan), "Tipo de plan no válido.")
    };
}