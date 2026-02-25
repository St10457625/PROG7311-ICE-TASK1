using System.ComponentModel.DataAnnotations;

namespace RegICE.Models
{
    public class Event
    {
        [Key]
        public int Id { get; set; }
        public string title { get; set; }

        public ICollection<Roles> roles { get; set; } = new List<Roles>();
    }
}
