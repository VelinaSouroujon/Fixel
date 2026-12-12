using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using static Fixel.Data.Common.Constants;

namespace Fixel.Data.Models
{
    [Index(nameof(RepairTicketId), IsUnique = true)]
    public class DiagnosticFee
    {
        public int Id { get; set; }

        [Required]
        [Precision(DefaultPrecision, DefaultScale)]
        public decimal Fee { get; set; }

        [Required]
        public FeeType FeeType { get; set; }

        [Required]
        public int RepairTicketId { get; set; }

        [ForeignKey(nameof(RepairTicketId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public RepairTicket RepairTicket { get; set; } = null!;

    }

    public enum FeeType
    {
        Credited = 0,
        ChargedOnTop = 1
    }
}
