using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NEWAPIAssess.Models;
using NEWAPIAssess.Services;

namespace NEWAPIAssess.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParticipantController : ControllerBase
    {
        private readonly ParticipantService rep;

        public ParticipantController(ParticipantService rep)
        {
            this.rep = rep;
        }


        [HttpGet]
        [Authorize(Roles = "Participant")]
        public async Task<IEnumerable<Participant>> GetallParticipant()
        {
            return await rep.getallPart();
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Participant")]
        public async Task<ActionResult<Participant>> GetParticipantBYId(int id)
        {
            return await rep.getpartbyId(id);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Participant>> AddParticipant(Participant participant)
        {
            return await rep.addPart(participant);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Participant>> EditParticipant(int id, Participant participant)
        {
            return await rep.updatePart(id, participant);
        }

        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Participant>> DeleteParticipant(int id)
        {
            return await rep.removePart(id);
        }

    }
}
