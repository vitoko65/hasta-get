using Microsoft.AspNetCore.Mvc;
using webapii.Models;
using webapii.Service;

namespace webapii.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly ProductoService _productoService;
    public ProductosController(ProductoService productoService)
    {
        _productoService = productoService;
    }
    [HttpGet]
 public ActionResult<List<Producto>> Get()
 {
 return _productoService.ObtenerTodos();
 }

}
