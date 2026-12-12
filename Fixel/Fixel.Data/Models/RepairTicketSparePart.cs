using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

using static Fixel.Data.Common.Constants;

namespace Fixel.Data.Models
{
    [PrimaryKey(nameof(RepairTicketId), nameof(SparePartId))]
    public class RepairTicketSparePart
    {
        public int RepairTicketId { get; set; }

        [ForeignKey(nameof(RepairTicketId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public RepairTicket RepairTicket { get; set; } = null!;

        public int SparePartId { get; set; }

        [ForeignKey(nameof(SparePartId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public SparePart SparePart { get; set; } = null!;

        [Required]
        public int Quantity { get; set; }

        [Required]
        [Precision(DefaultPrecision, DefaultScale)]
        public decimal Price { get; set; }

        [Required]
        public bool IsTakenFromStock { get; set; }

        [Required]
        public Disposition Disposition { get; set; } = Disposition.None;
    }

    public enum Disposition
    {
        None = 0,
        ReturnedToStock = 1,
        ChargedToCustomer = 2,
        WrittenOff = 3
    }
}
