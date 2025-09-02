using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NEWAPIAssess.Interfaces;
using NEWAPIAssess.Models;

namespace NEWAPIAssess.Services
{
    public class ParticipantService : IParticipants
    {
        private readonly Context con;

        public ParticipantService(Context con)
        {
            this.con = con;
        }

        public async Task<ActionResult<Participant>> addPart(Participant participant)
        {
            await con.participants.AddAsync(participant);
            con.SaveChangesAsync();
            return participant;
        }

        public async Task<IEnumerable<Participant>> getallPart()
        {
            return await con.participants.Include(e => e.sessionparticipants).ToListAsync();
        }

        public async Task<ActionResult<Participant>> getpartbyId(int id)
        {
            return await con.participants.FirstOrDefaultAsync(e => e.partcicpantId == id);
        }

        public async Task<ActionResult<Participant>> removePart(int id)
        {
            var res = await con.participants.FirstOrDefaultAsync(e => e.partcicpantId == id);
            con.SaveChangesAsync();
            return res;
        }

        public async Task<ActionResult<Participant>> updatePart(int id, Participant participant)
        {
            var res = await con.participants.FindAsync(id);
            res.Email = participant.Email;
            res.Phone = participant.Phone;
            res.Name = participant.Name;
            return res;
        }
    }
}
