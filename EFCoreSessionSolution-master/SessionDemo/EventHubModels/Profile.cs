namespace EventHub.Models
{
    public class Profile
    {
        public int Id { get; set; }
        public string? Bio { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? LogoPath { get; set; }

        // Foreign Key and Navigation
        public int OrganizerId { get; set; }
        public virtual Organizer Organizer { get; set; }
    }
}