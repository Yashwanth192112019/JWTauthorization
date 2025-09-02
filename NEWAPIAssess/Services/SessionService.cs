using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NEWAPIAssess.Interfaces;
using NEWAPIAssess.Models;
using System.Runtime.InteropServices;

namespace NEWAPIAssess.Services
{
    public class SessionService : Intersession
    {
        private readonly Context _context;


        public SessionService(Context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Session>> GetallSessions()
        {
            return await _context.sessions.Include(e => e.sessionparticipants).ToListAsync();
        }

        public async Task<ActionResult<Session>> getSessionbyId(int id)
        {
            return await _context.sessions.FirstOrDefaultAsync(e => e.SessionId == id);
        }

        public async Task<ActionResult<Session>> removeSession(int id)
        {
            var res = await _context.sessions.FirstOrDefaultAsync(e => e.SessionId.Equals(id));
            _context.Remove(res);
            _context.SaveChangesAsync();
            return res;
        }


        


    }
}
