using SGC.Abstracciones.DTOs;
using SGC.Abstracciones.Entidades;

namespace SGC.LogicaDeNegocio.Servicios;

/// <summary>Reglas de los documentos adjuntos: PDF/PNG/JPG, máx. 5 archivos, 5 MB c/u y 10 MB por operación.</summary>
public static class ValidacionDocumentos
{
    public const int MaxArchivos = 5;
    public const int MaxBytesArchivo = 5 * 1024 * 1024;
    public const int MaxBytesTotal = 10 * 1024 * 1024;

    public static string? Error(IReadOnlyList<DocumentoEntrada> documentos)
    {
        if (documentos.Count > MaxArchivos) return $"Máximo {MaxArchivos} archivos por operación.";
        long total = 0;
        foreach (var d in documentos)
        {
            if (d.Contenido.Length == 0) return $"El archivo '{d.Nombre}' está vacío.";
            if (d.Contenido.Length > MaxBytesArchivo) return $"El archivo '{d.Nombre}' supera 5 MB.";
            total += d.Contenido.Length;
            if (!FirmaValida(d)) return $"'{d.Nombre}' no es un PDF, PNG o JPG válido.";
        }
        return total > MaxBytesTotal ? "Los archivos superan 10 MB en total." : null;
    }

    // Se valida extensión y firma real del archivo, no solo el nombre.
    private static bool FirmaValida(DocumentoEntrada d)
    {
        var b = d.Contenido;
        return Path.GetExtension(d.Nombre).ToLowerInvariant() switch
        {
            ".pdf" => b.Length > 4 && b[0] == 0x25 && b[1] == 0x50 && b[2] == 0x44 && b[3] == 0x46,
            ".png" => b.Length > 8 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47,
            ".jpg" or ".jpeg" => b.Length > 3 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF,
            _ => false
        };
    }

    public static DocumentoCredito Convertir(DocumentoEntrada d, int usuario)
    {
        var nombre = Path.GetFileName(d.Nombre);
        if (nombre.Length > 255) nombre = nombre[^255..];
        return new DocumentoCredito { Nombre = nombre, Contenido = d.Contenido, UsuarioId = usuario, Fecha = DateTime.UtcNow };
    }
}
