using Application.Interfaces;

namespace Application.Services;

public class CodigoUnicoGenerator : ICodigoUnicoGenerator
{
    public string GenerarCodigoProductoErp()
    {
        return GenerarCodigo("ERP");
    }

    public string GenerarCodigoBarra()
    {
        return GenerarCodigo("CB");
    }

    private static string GenerarCodigo(string prefijo)
    {
        var fecha = DateTime.UtcNow.ToString("yyyyMMdd");
        var sufijo = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        return $"{prefijo}-{fecha}-{sufijo}";
    }
}
