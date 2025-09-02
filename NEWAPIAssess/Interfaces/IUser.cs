using Microsoft.AspNetCore.Mvc;
using NEWAPIAssess.Models;

namespace assessmentonAPI.Interfaces
{
    public interface IUser
    {
        Task<IEnumerable<User>> GetallUsersAsync();

        Task<ActionResult<User>> getuserbyId(int id);

        Task<ActionResult<User>> adduser(User user);

        Task<ActionResult<User>> updateuser(int id, User user);

        Task<ActionResult<User>> deleteuser(int id);

    }
}
