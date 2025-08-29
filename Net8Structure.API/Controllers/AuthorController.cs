using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Net8Structure.Core.Interfaces;

namespace Net8Structure.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly IAuthorRepository _repo;
        public AuthorController(IAuthorRepository repo)
        {
            this._repo = repo;
        }

        [HttpGet("GetData")]
        public IActionResult GetData()
        {
            var data = _repo.GetAuthors();
            return Ok(data);
        }

        [HttpGet("GetCourses")]
        public IActionResult GetCourses()
        {
            var data = _repo.GetCourses();
            return Ok(data);
        }
    }
}
