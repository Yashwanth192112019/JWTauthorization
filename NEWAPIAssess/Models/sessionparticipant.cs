namespace NEWAPIAssess.Models
{
    public class sessionparticipant
    {

        public int SessionId { get; set; }

        public Session session { get; set; }

        public int participantId { get; set; }

        public Participant Participant { get; set; }

    }
}
