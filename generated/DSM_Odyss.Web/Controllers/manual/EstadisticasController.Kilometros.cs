// Código manual (no generado por HARIA): kilómetros recorridos para el panel de estadísticas
// y el Passport Recap (CU-19, CU-20, RF-12). El cálculo está en Utils/Geo/CalculadoraKilometros.cs.
using DSM_Odyss.Web.Utils.Geo;

namespace DSM_Odyss.Web.Controllers;

public partial class EstadisticasController
{
    /// <summary>
    /// Suma los kilómetros de los viajes del usuario conectado que empiezan en <paramref name="anyo"/>.
    /// Abre su propia unidad de trabajo para poder leer las paradas y actividades de cada viaje.
    /// </summary>
    private async Task<int> CalcularKilometrosDelAnyoAsync(int anyo)
    {
        if (!int.TryParse(User.Identity?.Name, out int clienteId)) return 0;

        await using var uow = _useCaseUnitOfWorkFactory.Create();
        var cliente = await uow.ClienteRepository.ReadAsync(clienteId);
        if (cliente is null) return 0;

        var viajesDelAnyo = cliente.Viajes.Where(v => v.FechaInicio.Year == anyo);
        return CalculadoraKilometros.CalcularKm(viajesDelAnyo);
    }
}
