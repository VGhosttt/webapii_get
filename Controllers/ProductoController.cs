using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Mvc;
using webapii.Models;
using webapii.Services;
namespace webapii.Controllers;
// creandoi rutas 
[ApiController]
[Route("api/[Controller]")]
public class ProductoController : ControllerBase
{
    private readonly ProductoService _productoService;
    public ProductoController(ProductoService productoService)
    {
        _productoService = productoService;
    }
    // obtener todos los datos
    [HttpGet]
    public ActionResult<List<Producto>> Get()
    {
        return _productoService.ObtenerTodos();
        
    }
}