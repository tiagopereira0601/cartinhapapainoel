using Microsoft.AspNetCore.Mvc;
using PapaiNoel.Application;
using PapaiNoel.Domain;

namespace PapaiNoel.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartinhasController : ControllerBase
    {
        private readonly ICartinhaService _service;

        public CartinhasController(ICartinhaService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Post(Cartinha c)
        {
            try
            {
                _service.Create(c);
                return Ok("Carta enviada com sucesso!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_service.GetAll());
        }
    }
}
