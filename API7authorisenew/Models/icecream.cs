using System.ComponentModel.DataAnnotations;

namespace API7authorisenew.Models
{
    public class icecream
    {
        [Key]
        public int IceId { get; set; }
        public string IceName { get; set; }
        public int scoops {  get; set; }
    }
}
