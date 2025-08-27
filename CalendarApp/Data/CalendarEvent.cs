using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalendarApp.Data
{
    public class CalendarEvent
    {
        public int Id { get; set; }

        [Required, StringLength(80)]
        public string Title { get; set; } = "";

        [StringLength(1000)]
        public string? Description { get; set; }

        [DataType(DataType.Date)]
        public DateTime Date { get; set; }   

        [Required]
        public string UserId { get; set; } = "";
        [ForeignKey(nameof(UserId))]
        public AppUser? User { get; set; }

        public decimal Duration { get; set; }

        public string? Link { get; set; }
    }
}
