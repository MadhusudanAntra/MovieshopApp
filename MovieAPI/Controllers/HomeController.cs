using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace MovieAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { Id = 1, Name = "David", Phone = "9874563210" });
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var people = new[]
            {
                new { Id = 1, Name = "David", Phone = "9874563210" },
                new { Id = 2, Name = "Alice", Phone = "1234567890" },
                new { Id = 3, Name = "Bob", Phone = "5554443322" }
           };

            return Ok(people.Where(x => x.Id == id));
        }

        [HttpPost]
        public IActionResult Login([FromBody]string username)
        {
            return Ok(new { Message = $"Welcome, {username}!" });
        }

        [HttpPost]
        public IActionResult AddEmployee(Employee emp) {
            return Ok(emp);
        }

        [HttpDelete("{id:int:min(1)}/{name:maxlength(5)}")]
        public IActionResult DeleteEmployee(int id) {
            return Ok(new { Id = id, Name = "Deleted", Phone = "0000000000" });
        }
    }



}
