using Microsoft.AspNetCore.Mvc;
using NEWAPIAssess.Models;

namespace NEWAPIAssess.Interfaces
{
    public interface Intersession
    {
        public Task<IEnumerable<Session>> GetallSessions();

        public Task<ActionResult<Session>> getSessionbyId(int id);


        public Task<ActionResult<Session>> removeSession(int id);

    }
}
