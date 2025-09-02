
using NEWAPIAssess.Models;

namespace assessmentonAPI.Interfaces
{
    public interface ITokenGenerate
    {
        public string GenerateToken(User user);
        
    }
}
