using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using testowy.Dtos.User;
using testowy.Interfaces;
using testowy.Models;

namespace testowy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly ITokenService _tokenService;
        private readonly SignInManager<User> _signInManager;
        public UsersController(UserManager<User> userManager, ITokenService tokenService, SignInManager<User> signInManager) 
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _signInManager = signInManager;
        }

        [HttpPost("register")]
        public async Task<ActionResult<NewUserDto>> Register([FromBody] RegisterUserDto request)
        {
            try
            {
                if(!ModelState.IsValid)
                    return BadRequest(ModelState);

                var user = new User
                {
                    UserName = request.Username,
                    Email = request.Email,
                };

                var createdUser = await _userManager.CreateAsync(user, request.Password);

                if (!createdUser.Succeeded)
                    return BadRequest(createdUser.Errors);
                
                var roleResult = await _userManager.AddToRoleAsync(user, "User");

                if (!roleResult.Succeeded)
                    return BadRequest(roleResult.Errors);

                var response = new NewUserDto
                {
                    UserName = user.UserName,
                    Email = user.Email,
                    Token = _tokenService.CreateToken(user)
                };

                return Ok(response);
            }
            catch (Exception e)
            {
                return StatusCode(500, e);
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<NewUserDto>> Login(LoginDto request)
        {
            if (!ModelState.IsValid) 
                return BadRequest(ModelState);

            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == request.Username);

            if (user is null)
                return Unauthorized("Invalid username or password");

            var match = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);

            if (!match.Succeeded)
                return Unauthorized("Invalid username or password");

            var response = new NewUserDto
            {
                UserName = user.UserName,
                Email = user.Email,
                Token= _tokenService.CreateToken(user)
            };

            return Ok(response);
        }
    }
}
