using BlazorGameClient.Models;

namespace BlazorGameClient.Interfaces;

/// <summary>
/// Interfaz para el servicio de productos
/// Define los métodos para consumir la API de productos
/// </summary>
public interface IProductoService
{
    /// <summary>
    /// Obtiene todos los productos disponibles
    /// </summary>
    /// <returns>Lista de productos</returns>
    Task<List<Producto>> GetProductosAsync();

    /// <summary>
    /// Obtiene un producto específico por su ID
    /// </summary>
    /// <param name="id">ID del producto</param>
    /// <returns>Producto encontrado o null</returns>
    Task<Producto?> GetProductoByIdAsync(int id);

    /// <summary>
    /// Obtiene productos filtrados por categoría
    /// </summary>
    /// <param name="categoriaId">ID de la categoría</param>
    /// <returns>Lista de productos de la categoría</returns>
    Task<List<Producto>> GetProductosPorCategoriaAsync(int categoriaId);

    /// <summary>
    /// Busca productos por nombre
    /// </summary>
    /// <param name="termino">Término de búsqueda</param>
    /// <returns>Lista de productos que coinciden</returns>
    Task<List<Producto>> BuscarProductosAsync(string termino);
}
