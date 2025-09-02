using Microsoft.AspNetCore.Mvc;
using NEWAPIAssess.Models;

namespace NEWAPIAssess.Interfaces
{
    public interface IParticipants
    {
        public Task<IEnumerable<Participant>> getallPart();

        public Task<ActionResult<Participant>> getpartbyId(int id);

        public Task<ActionResult<Participant>> addPart(Participant participant);

        public Task<ActionResult<Participant>> removePart(int id);

        public Task<ActionResult<Participant>> updatePart(int id, Participant participant);
    }
}
