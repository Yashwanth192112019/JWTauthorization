using System.ComponentModel.DataAnnotations;

namespace NEWAPIAssess.Models
{
    public class Event
    {
        [Key]
        public int EventID { get; set; }

        [Required]
        [MaxLength(50)]
        public string Title { get; set; }

        [Required]
        [MaxLength(50)]
        public string Description { get; set; }
        [Required]
        public DateTime Date {  get; set; }

        [Required]
        public string Location { get; set; }

        public ICollection<Session> sessions { get; set; } = new List<Session>();

    }
}
