namespace BlazorGameClient.Models;

/// <summary>
/// Modelo de Producto para el cliente Blazor WebAssembly
/// Representa un producto del e-commerce de videojuegos
/// </summary>
public class Producto
{
    /// <summary>
    /// Identificador único del producto
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nombre del producto
    /// </summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Descripción detallada del producto
    /// </summary>
    public string Descripcion { get; set; } = string.Empty;

    /// <summary>
    /// Precio actual del producto
    /// </summary>
    public decimal Precio { get; set; }

    /// <summary>
    /// Cantidad en stock disponible
    /// </summary>
    public int Stock { get; set; }

    /// <summary>
    /// Indica si el producto está disponible (tiene stock)
    /// </summary>
    public bool EnStock => Stock > 0;

    /// <summary>
    /// Indica si es un producto digital
    /// </summary>
    public bool EsDigital { get; set; }

    /// <summary>
    /// Categoría del producto (Juegos, Consolas, Controles, FunkoPops)
    /// </summary>
    public int CategoriaId { get; set; }

    /// <summary>
    /// Nombre de la categoría
    /// </summary>
    public string? CategoriaNombre { get; set; }

    /// <summary>
    /// Género del juego (RPG, FPS, etc.)
    /// </summary>
    public string? Genero { get; set; }

    /// <summary>
    /// Requisitos del sistema para juegos
    /// </summary>
    public string? RequisitosSistema { get; set; }

    /// <summary>
    /// URL del trailer o video del producto
    /// </summary>
    public string? TrailerUrl { get; set; }

    /// <summary>
    /// URLs de las imágenes del producto
    /// </summary>
    public List<string> ImagenUrls { get; set; } = new List<string>();

    /// <summary>
    /// Porcentaje de descuento aplicado
    /// </summary>
    public int? Descuento { get; set; }

    /// <summary>
    /// Calcula el precio con descuento
    /// </summary>
    public decimal PrecioConDescuento
    {
        get
        {
            if (Descuento.HasValue && Descuento > 0)
            {
                return Precio - (Precio * Descuento.Value / 100);
            }
            return Precio;
        }
    }

    /// <summary>
    /// Cantidad de reseñas del producto
    /// </summary>
    public int CantidadResenas { get; set; }

    /// <summary>
    /// Calificación promedio del producto
    /// </summary>
    public decimal CalificacionPromedio { get; set; }
}
