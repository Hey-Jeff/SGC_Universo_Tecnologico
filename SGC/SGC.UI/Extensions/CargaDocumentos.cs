using SGC.Abstracciones.DTOs;

namespace SGC.UI.Extensions;

/// <summary>Convierte los IFormFile recibidos en DocumentoEntrada. La validación de negocio la hace el servicio.</summary>
public static class CargaDocumentos
{
    private const int MaxArchivos = 5;
    private const long MaxBytes = 5 * 1024 * 1024;

    public static async Task<IReadOnlyList<DocumentoEntrada>> LeerAsync(IEnumerable<IFormFile>? archivos)
    {
        var lista = new List<DocumentoEntrada>();
        foreach (var archivo in archivos?.Where(a => a.Length > 0) ?? Enumerable.Empty<IFormFile>())
        {
            if (lista.Count >= MaxArchivos) throw new InvalidDataException($"Máximo {MaxArchivos} archivos por operación.");
            if (archivo.Length > MaxBytes) throw new InvalidDataException($"El archivo '{archivo.FileName}' supera 5 MB.");
            using var ms = new MemoryStream();
            await archivo.CopyToAsync(ms);
            lista.Add(new DocumentoEntrada(archivo.FileName, ms.ToArray()));
        }
        return lista;
    }
}
