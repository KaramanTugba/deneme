using hadiMamaAl.Business.Operations.User;
using hadiMamaAl.Business.Operations.User.Dtos;
using hadiMamaAl.WebApi.Jwt;
using hadiMamaAl.WebApi.Modals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace hadiMamaAl.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly IUserService _userser;
        public AuthController(IUserService userService)
        {
            _userser = userService;
        }


        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterRequest req)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var addUserDto = new AddUserDto
            {
                Email = req.Email,
                FirstName = req.FirstName,
                LastName = req.LastName,
                Password = req.Password,
                BirthDate = req.BirthDate,

            };

            var result = await _userser.AddUser(addUserDto);
            if (result.IsSucceed)
                return Ok();
            else
                return BadRequest(result.Message);
        }

        [HttpPost("Login")]
        public IActionResult Login(LoginRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = _userser.LoginUser(new LoginUserDto { Email = request.Email, Password = request.Password });

            if (!result.IsSucceed)
                return BadRequest(result.Message);


            var user = result.Data;
            var configuration = HttpContext.RequestServices.GetRequiredService<IConfiguration>();

            var token = JwtHelper.GenerateJwtToken(new JwtDto

            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = user.Role,
                SecretKey = configuration["Jwt:SecretKey"]!,
                Issuer = configuration["Jwt:Issuer"]!,
                Audience = configuration["Jwt:Audience"]!,
                ExpireMinutes = int.Parse(configuration["Jwt:ExpireMinutes"]!)

            });

            return Ok(new LoginResponse

            {
                Message = "Giriş yapıldı.",
                Token = token
            });


        }

        [HttpGet("me")]
        [Authorize]
        public IActionResult GetMyUser()
        {
            {
                return Ok();

            }

        }
    }
}
