using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static Fixel.Common.Constants.Validation.TestConstants;

namespace Fixel.Data.Models
{
    public class Test
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int RepairTicketId { get; set; }

        [ForeignKey(nameof(RepairTicketId))]
        public RepairTicket RepairTicket { get; set; } = null!;

        [Required]
        public bool Success { get; set; }

        [MaxLength(NotesMaxLength)]
        public string? Notes { get; set; }

        [Required]
        public DateTime DateTime { get; set; }
    }
}
