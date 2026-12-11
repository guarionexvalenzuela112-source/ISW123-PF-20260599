using System;
using System.Threading;
using System.Threading.Tasks;

public class ProcesadorCuotas
{
    public async Task<decimal> ProcesarCuotasAsync(
        List<Miembro> miembros, IProgress<int> progreso, CancellationToken cancelar)
    {
        decimal total = 0m;
        int procesados = 0;
        foreach (var miembro in miembros)
        {
            cancelar.ThrowIfCancellationRequested();
            await Task.Delay(500, cancelar);
            total += miembro.CalcularCuota(miembro.Plan);
            procesados++;
            progreso.Report(procesados * 100 / miembros.Count);
        }
        return total;
    }
}