using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Fixel.Data.Models
{
    [Index(nameof(RepairTicketId), IsUnique = true)]
    public class Warranty
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int NumberOfDays { get; set; }

        [Required]
        public DateOnly EndDate { get; set; }

        [Required]
        public int RepairTicketId { get; set; }

        [ForeignKey(nameof(RepairTicketId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public RepairTicket RepairTicket { get; set; } = null!;
    }
}
