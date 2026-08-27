using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EventHub.Models
{
    [Table("Organizers")]
    public class Organizer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(100)]
        public string? CompanyName { get; set; }

        public bool IsVerified { get; set; }

        // Navigation Property: One-to-One
        public virtual Profile Profile { get; set; }

        // Navigation Property: One-to-Many
        public virtual ICollection<Event> Events { get; set; } = new HashSet<Event>();
    }
}