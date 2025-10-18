using BlazingPizza.Backend.Data;
using BlazingPizza.Backend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BlazingPizza.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpecialsController : ControllerBase
    {
        private readonly ISpecials _specials;

        public SpecialsController(ISpecials specials) 
        { 
            _specials = specials;
        }

        [HttpGet]
        public async Task<ActionResult<List<PizzaSpecial>>> GetSpecials()
        {
            var specials = await _specials.GetSpecials();
            return Ok(specials);
        }

    }
}
