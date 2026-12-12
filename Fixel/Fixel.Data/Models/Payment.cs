using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using static Fixel.Data.Common.Constants;

namespace Fixel.Data.Models
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int RepairTicketId { get; set; }

        [ForeignKey(nameof(RepairTicketId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public RepairTicket RepairTicket { get; set; } = null!;

        [Required]
        public PaymentMethod PaymentMethod { get; set; }

        [Required]
        [Precision(DefaultPrecision, DefaultScale)]
        public decimal Amount { get; set; }

        [Required]
        public DateTime DateTime { get; set; }
    }

    public enum PaymentMethod
    {
        Cash = 1,
        Card = 2,
        BankTransfer = 3
    }
}
