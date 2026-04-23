using ApplicationCore.Contract.Services;
using ApplicationCore.Models.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MovieAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class GenreController : ControllerBase
    {
        private readonly IGenreService genreService;

        public GenreController(IGenreService genreService)
        {
            this.genreService = genreService;
        }
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(genreService.GetAllGenres());
        }
        [HttpPost]
        public IActionResult AddGenre(GenreRequest genreRequest) { 
         if(genreService.AddGenre(genreRequest)>0)
            {
                return Ok("Genre added successfully");
            }
            else
            {
                return BadRequest("Failed to add genre");
            }
        }
         
    }
}
