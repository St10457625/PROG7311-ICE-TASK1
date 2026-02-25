using System.ComponentModel.DataAnnotations;

namespace RegICE.Models
{
    public class Roles
    {
        [Key]
        public int Id { get; set; }
        public string name { get; set; }


        public int? EventId { get; set; }
        public Event? Event { get; set; }
    }
}
