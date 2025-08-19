using System.ComponentModel.DataAnnotations;

namespace API7authorisenew.Models
{
    public class user
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        public string role { get; set; }
    }
}
