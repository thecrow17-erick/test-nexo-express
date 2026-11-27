namespace Application.Strategies;

public interface IEstrategiaNegocioManager
{
    IReglasNegocioStrategy EstrategiaActual { get; }
    void CambiarEstrategia(TipoEstrategia tipo);
}
