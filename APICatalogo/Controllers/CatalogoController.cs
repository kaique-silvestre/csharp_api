using Microsoft.AspNetCore.Mvc;

namespace APICatalogo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CatalagoController : ControllerBase
    {
        [HttpGet("Teste")]
        public string Teste()
        {
            return "Teste OK!";
        }
    }
}
