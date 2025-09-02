using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NEWAPIAssess.Models;
using NEWAPIAssess.Services;

namespace NEWAPIAssess.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly EventService rep;

        public EventController(EventService rep)
        {
            this.rep = rep;
        }


        [HttpGet]
        [Authorize(Roles = "Participant")]
        public async Task<IEnumerable<Event>> GetallEvents()
        {
            return await rep.getallEvents();
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Participant")]
        public async Task<ActionResult<Event>> GetEventBYId(int id)
        {
            return await rep.geteventbyId(id);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Event>> AddEvent(Event even)
        {
            return await rep.addEvent(even);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Event>> EditEvent(int id, Event even)
        {
            return await rep.updateEvent(id, even);
        }

        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Event>> DeleteEvent(int id)
        {
            return await rep.removeEvent(id);
        }

    }
}
