using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NEWAPIAssess.Models
{
    public class Session
    {
        [Key]
        public int SessionId { get; set; }
        [MaxLength(50)]
        [Required]
        public string Title { get; set; }
        [MaxLength(50)]
        [Required]
        public string Speaker { get; set; }

        public DateTime starttime { get; set; }
        public DateTime endtime { get; set; }

        [ForeignKey("Event")]
        public int EventId { get; set; }

        public ICollection<sessionparticipant> sessionparticipants { get; set; } = new List<sessionparticipant>();

    }
}
