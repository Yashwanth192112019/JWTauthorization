using assessmentonAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NEWAPIAssess.Models;

namespace assessmentonAPI.services
{
    public class UserService : IUser
    {
        private readonly Context rep;

        public UserService(Context rep)
        {
            this.rep = rep;
        }

        public async Task<IEnumerable<User>> GetallUsersAsync()
        {
            return await rep.users.ToListAsync();
        }

        public async Task<ActionResult<User>> getuserbyId(int id)
        {
            return await rep.users.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<ActionResult<User>> updateuser(int id, User user)
        {
            var res = await rep.users.FindAsync(id);
            res.Email = user.Email;
            res.Password = user.Password;
            res.Role = user.Role;
            res.Id = id;
            res.Name = user.Name;
            rep.SaveChangesAsync();
            return res;
        }

        public async Task<ActionResult<User>> adduser(User user)
        {
            rep.users.AddAsync(user);
            rep.SaveChangesAsync();
            return user;

        }

        public async Task<ActionResult<User>> deleteuser(int id)
        {
            var res = await rep.users.FindAsync(id);
            rep.Remove(res);
            return res;
        }


    }
}
