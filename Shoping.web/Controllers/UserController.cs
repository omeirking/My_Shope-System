
using Microsoft.AspNetCore.Mvc;
using MyShope.Models.DTOModels;
using MyShope.Models.models;
using MyShope.Models.Service;
using System.Security.Claims;

namespace Shoping.web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly IServiceSecuority _serviceSecuority;
        public UserController(IServiceSecuority serviceSecuority)
        {
            _serviceSecuority = serviceSecuority;
        }
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromForm] RegisterDto register)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await _serviceSecuority.RegisterAsync(register);
            if(result.IsAuthenticated == false)
            {
                return BadRequest(result.Message);
            }



            return Ok( new {token = result.Token,expiration = result.ExpiresOn});
        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginSecority login)
        {
            if (!ModelState.IsValid)
                return BadRequest();
            var result = await _serviceSecuority.LoginAsync(login);
            if (result.IsAuthenticated == false)
            {
                return BadRequest(result.Message);
            }


            return Ok(result);
        }

        [HttpPost("AddRole")]
        public async Task<IActionResult> AddRole(AddToRole addToRole)
        {
            if (!ModelState.IsValid)
                return BadRequest();
            var result = await _serviceSecuority.AddRoleAsync(addToRole);
            if (!string.IsNullOrEmpty(result))
                return BadRequest(result);


            return Ok(result);
        }

        [HttpPost("MangeProfile")]

        public async Task<IActionResult> MangePofile(RegisterDto register)
        {
            var userid = User.FindFirstValue(ClaimTypes.Name);
            var result =  _serviceSecuority.EditProfile(register, userid);

            return Ok(result);
        }



    }
}
