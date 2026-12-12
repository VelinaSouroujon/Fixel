using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using static Fixel.Common.Constants.Validation.CommonConstants;

namespace Fixel.Data.Models
{
    [Index(nameof(RepairTicketId), IsUnique = true)]
    public class DeviceCollection
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime DateTime { get; set; }

        [Required]
        [MaxLength(FullNameMaxLength)]
        public string CollectedBy { get; set; } = null!;

        [Required]
        public int RepairTicketId { get; set; }

        [ForeignKey(nameof(RepairTicketId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public RepairTicket RepairTicket { get; set; } = null!;
    }
}
