using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NEWAPIAssess.Models;
using NEWAPIAssess.Services;

namespace NEWAPIAssess.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessionController : ControllerBase
    {
        private readonly SessionService ser;

        public SessionController(SessionService ser)
        {
            this.ser = ser;
        }

        [HttpGet]
        [Authorize(Roles = "Participant")]
        public async Task<IEnumerable<Session>> GetallSessions()
        {
            return await ser.GetallSessions();
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Participant")]
        public async Task<ActionResult<Session>> GetSessionBYId(int id)
        {
            return await ser.getSessionbyId(id);
        }

        

        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Session>> DeleteSession(int id)
        {
            return await ser.removeSession(id);
        }

    }
}
