using BlazorGameClient.Interfaces;
using BlazorGameClient.Models;
using System.Text.Json;

namespace BlazorGameClient.Services;

/// <summary>
/// Servicio para consumir la API de productos
/// Maneja la comunicación HTTP con el backend
/// </summary>
public class ProductoService : IProductoService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ProductoService> _logger;
    private readonly IConfiguration _configuration;

    /// <summary>
    /// Constructor del servicio
    /// Inyecta las dependencias necesarias
    /// </summary>
    public ProductoService(HttpClient httpClient, ILogger<ProductoService> logger, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _logger = logger;
        _configuration = configuration;
    }

    /// <summary>
    /// Obtiene todos los productos disponibles
    /// </summary>
    public async Task<List<Producto>> GetProductosAsync()
    {
        try
        {
            _logger.LogInformation("Iniciando solicitud para obtener todos los productos");

            var response = await _httpClient.GetAsync("productos");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var productos = JsonSerializer.Deserialize<List<Producto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Producto>();

            _logger.LogInformation($"Se obtuvieron {productos.Count} productos correctamente");
            return productos;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError($"Error al consumir la API de productos: {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error inesperado al obtener productos: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Obtiene un producto específico por su ID
    /// </summary>
    public async Task<Producto?> GetProductoByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation($"Iniciando solicitud para obtener producto con ID {id}");

            var response = await _httpClient.GetAsync($"productos/{id}");

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning($"Producto con ID {id} no encontrado (Status: {response.StatusCode})");
                return null;
            }

            var content = await response.Content.ReadAsStringAsync();
            var producto = JsonSerializer.Deserialize<Producto>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            _logger.LogInformation($"Producto {id} obtenido correctamente");
            return producto;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError($"Error al consumir la API para obtener producto {id}: {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error inesperado al obtener producto {id}: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Obtiene productos filtrados por categoría
    /// </summary>
    public async Task<List<Producto>> GetProductosPorCategoriaAsync(int categoriaId)
    {
        try
        {
            _logger.LogInformation($"Iniciando solicitud para obtener productos de categoría {categoriaId}");

            var response = await _httpClient.GetAsync($"productos?categoriaId={categoriaId}");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var productos = JsonSerializer.Deserialize<List<Producto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Producto>();

            _logger.LogInformation($"Se obtuvieron {productos.Count} productos de la categoría {categoriaId}");
            return productos;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError($"Error al obtener productos de categoría {categoriaId}: {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error inesperado al obtener productos por categoría: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Busca productos por nombre
    /// </summary>
    public async Task<List<Producto>> BuscarProductosAsync(string termino)
    {
        try
        {
            _logger.LogInformation($"Iniciando búsqueda de productos con término: {termino}");

            var response = await _httpClient.GetAsync($"productos/buscar?termino={Uri.EscapeDataString(termino)}");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var productos = JsonSerializer.Deserialize<List<Producto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Producto>();

            _logger.LogInformation($"Se encontraron {productos.Count} productos con el término '{termino}'");
            return productos;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError($"Error al buscar productos con término '{termino}': {ex.Message}");
            return new List<Producto>();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error inesperado al buscar productos: {ex.Message}");
            return new List<Producto>();
        }
    }
}
