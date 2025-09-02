using System.ComponentModel.DataAnnotations;

namespace NEWAPIAssess.Models
{
    public class Participant
    {
        [Key]
        public int partcicpantId {  get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [Phone]
        public string Phone { get; set; }


        public ICollection<sessionparticipant> sessionparticipants { get; set; } = new List<sessionparticipant>();

    }
}
