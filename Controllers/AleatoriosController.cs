using APIAleatorios.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIAleatorios.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AleatoriosController : ControllerBase
    {
        private readonly IDiccionarioService _diccionarioService;

        public AleatoriosController(IDiccionarioService diccionarioService)
        {
            _diccionarioService = diccionarioService;
        }

        [HttpGet("numero")]
        public IActionResult numero()
        {
            Random rnd = new Random();
            int numero = rnd.Next(1, 999999);
            return Ok(new { numero = numero });
        }

        [HttpGet("palabra")]
        public IActionResult palabra()
        {
            return Ok(new { palabra = _diccionarioService.ObtenerPalabraAleatoria() });
        }

        [HttpGet("color")]
        public IActionResult color()
        {
            Random random = new Random();
            int red = random.Next(1, 255);
            int green = random.Next(1, 255);
            int blue = random.Next(1, 255);

            // Lo transformamos en Hexagesimal
            string colorHex = $"#{red.ToString("X2")}{green.ToString("X2")}{blue.ToString("X2")}";
            return Ok(new { color = colorHex });
        }
    }
}
