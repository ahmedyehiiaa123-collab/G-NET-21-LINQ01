namespace EventHub.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int MaxAttendees { get; set; }

        // Self-referencing relationship (Parent-Session)
        public int? ParentEventId { get; set; }
        public virtual Event? ParentEvent { get; set; }
        public virtual ICollection<Event> Sessions { get; set; } = new HashSet<Event>();

        // Relationship to Organizer
        public int OrganizerId { get; set; }
        public virtual Organizer Organizer { get; set; }

        // Many-to-Many through Registration
        public virtual ICollection<Registration> Registrations { get; set; } = new HashSet<Registration>();
    }
}