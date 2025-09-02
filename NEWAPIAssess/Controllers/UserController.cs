using assessmentonAPI.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NEWAPIAssess.Models;
using NEWAPIAssess.Services;

namespace NEWAPIAssess.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserService rep;

        public UserController(UserService rep)
        {
            this.rep = rep;
        }


        [HttpGet]
        public async Task<IEnumerable<User>> GetallUSers()
        {
            return await rep.GetallUsersAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUserBYId(int id)
        {
            return await rep.getuserbyId(id);
        }

        [HttpPost]
        [Authorize(Roles = "Participant")]
        public async Task<ActionResult<User>> AddUser(User user)
        {
            return await rep.adduser(user);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<User>> EditUser(int id, User user)
        {
            return await rep.updateuser(id, user);
        }

        [HttpDelete]
        [Authorize(Roles = "Admin, Participant")]
        public async Task<ActionResult<User>> DeleteUser(int id)
        {
            return await rep.deleteuser(id);
        }
    }
}
