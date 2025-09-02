using assessmentonAPI.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using NEWAPIAssess.Models;

namespace assessmentonAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        private readonly Context _con;
        private readonly ITokenGenerate _tokenService;
        public TokenController(Context con, ITokenGenerate tokenService)
        {
            _con = con;
            _tokenService = tokenService;
        }
        [HttpPost]
        public async Task<IActionResult> Post(User login)
        {
            if (login != null && !string.IsNullOrEmpty(login.Name) &&
            !string.IsNullOrEmpty(login.Role))
            {
                var user = await GetUser(login.Name, login.Role);
                if (user != null)
                {
                    var token = _tokenService.GenerateToken(user);

                    return Ok(new { token });

                }
                else
                {
                    return BadRequest("Invalid credentials");
                }
            }
            else
            {
                return BadRequest("Invalid request data");
            }
        }
        private async Task<User> GetUser(string username, string role)
        {
            return await _con.users.FirstOrDefaultAsync(u => u.Name == username &&
            u.Role == role) ?? new User();
        }
    }
}
