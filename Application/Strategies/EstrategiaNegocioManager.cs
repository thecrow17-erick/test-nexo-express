using Domain.Exceptions;

namespace Application.Strategies;

public class EstrategiaNegocioManager : IEstrategiaNegocioManager
{
    private readonly IReadOnlyDictionary<TipoEstrategia, IReglasNegocioStrategy> _estrategias;
    private readonly Lock _lock = new();
    private IReglasNegocioStrategy _estrategiaActual;

    public EstrategiaNegocioManager(IEnumerable<IReglasNegocioStrategy> estrategias)
    {
        _estrategias = estrategias.ToDictionary(e => e.Tipo);

        if (!_estrategias.TryGetValue(TipoEstrategia.Base, out var estrategiaBase))
        {
            throw new InvalidOperationException(
                "No se encontró registrada la estrategia de negocio por defecto (Base).");
        }

        _estrategiaActual = estrategiaBase;
    }

    public IReglasNegocioStrategy EstrategiaActual
    {
        get
        {
            lock (_lock)
            {
                return _estrategiaActual;
            }
        }
    }

    public void CambiarEstrategia(TipoEstrategia tipo)
    {
        if (!_estrategias.TryGetValue(tipo, out var nuevaEstrategia))
        {
            throw new BusinessRuleException($"La estrategia de negocio '{tipo}' no está registrada.");
        }

        lock (_lock)
        {
            _estrategiaActual = nuevaEstrategia;
        }
    }
}
