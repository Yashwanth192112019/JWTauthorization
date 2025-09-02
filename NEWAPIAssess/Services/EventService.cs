using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NEWAPIAssess.Interfaces;
using NEWAPIAssess.Models;

namespace NEWAPIAssess.Services
{
    public class EventService : IEvent
    {
        private readonly Context _context;
        

        public EventService(Context context)
        {
            _context = context;
        }

        public async Task<ActionResult<Event>> addEvent(Event even)
        {
            _context.events.Add(even);
            await _context.SaveChangesAsync();
            return even;
        }

        public async Task<IEnumerable<Event>> getallEvents()
        {
            return await _context.events.Include(e => e.sessions).ToListAsync();
        }

        public async Task<ActionResult<Event>> geteventbyId(int id)
        {
            return await _context.events.FirstOrDefaultAsync(a => a.EventID == id);
        }

        public async Task<ActionResult<Event>> removeEvent(int id)
        {
            var res = await _context.events.FirstOrDefaultAsync(e => e.EventID == id);
            _context.Remove(res);
            _context.SaveChangesAsync();
            return res;
        }

        public async Task<ActionResult<Event>> updateEvent(int id, Event even)
        {
            var res =  await _context.events.FindAsync(id);
            res.EventID = even.EventID;
            res.Title = even.Title;
            res.Location = even.Location;
            res.Date = even.Date;
            res.Description = even.Description;
            _context.SaveChangesAsync();
            return res;
        }
    }
}
