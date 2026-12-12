using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static Fixel.Common.Constants.Validation.StatusHistoryConstants;

using static Fixel.Data.Common.Constants;

namespace Fixel.Data.Models
{
    public class StatusHistory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int RepairTicketId { get; set; }

        [ForeignKey(nameof(RepairTicketId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public RepairTicket RepairTicket { get; set; } = null!;

        [Required]
        public RepairStatus PreviousStatus { get; set; }

        [Required]
        public RepairStatus NewStatus { get; set; }

        [Precision(DefaultPrecision, DefaultScale)]
        public decimal? QuotedAmount { get; set; }

        [Required]
        public DateTime DateTime { get; set; }

        [Required]
        public StatusHistoryEntry EntryType { get; set; }

        [MaxLength(ReasonMaxLength)]
        public string? Reason { get; set; }

        public Approval? Approval { get; set; }
    }

    public enum StatusHistoryEntry
    {
        Normal = 0,
        FastForward = 1,
        Correction = 2
    }
}
