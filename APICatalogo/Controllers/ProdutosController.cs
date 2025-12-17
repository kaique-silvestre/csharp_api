using APICatalogo.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APICatalogo.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProdutosController : ControllerBase
    {
        // Injeção de dependência -- Lembrar de anotar e estudar isso
        private readonly APICatalogoDbContext _context;

        public ProdutosController(APICatalogoDbContext context)
        {
            _context = context;
        }
    }
}
