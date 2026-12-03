using mango_fusion.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace mango_fusion.Controllers
{
    [Route("api/[controller]")]
    [ApiController
        ]
    public class AuthTestConstroller : Controller
    {
        [HttpGet]
        [Authorize]
        public ActionResult<string> GetSomething()
        {
            return "You are an authorized user";
        }

        [HttpGet("{someValue:int}")]
        [Authorize(Roles =SD.Role_Admin)]
        public ActionResult<string> GetSomething(int someValue)
        {
            return "you are authorized user, with role of admin";
        }


    }
}
