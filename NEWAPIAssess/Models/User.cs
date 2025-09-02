using System.ComponentModel.DataAnnotations;

namespace NEWAPIAssess.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [Phone]
        public string Password { get; set; }
        public string Role { get; set; }
    }
}
