using Microsoft.AspNetCore.Mvc;
using NEWAPIAssess.Models;

namespace NEWAPIAssess.Interfaces
{
    public interface IEvent
    {

        public Task<IEnumerable<Event>> getallEvents();

        public Task<ActionResult<Event>> geteventbyId(int id);

        public Task<ActionResult<Event>> addEvent(Event even);

        public Task<ActionResult<Event>> removeEvent(int id);

        public Task<ActionResult<Event>> updateEvent(int id, Event even);
    }
}
