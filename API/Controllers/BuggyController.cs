using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    public class BuggyController : BaseApiController
    {
        [HttpGet("auth")]

        public IActionResult GetAuth()
        {

            return NotFound("UnAuthorize");
        }
        [HttpGet("server-error")]

        public IActionResult GetServerError()
        {
            throw new Exception("This is a server error");
        }

        [HttpGet("bad-request")]

        public IActionResult GetBadRequest()
        {
            return BadRequest("This is a bad request");
        }
    }
}