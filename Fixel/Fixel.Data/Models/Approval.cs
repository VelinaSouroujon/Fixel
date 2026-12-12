using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using static Fixel.Common.Constants.Validation.CommonConstants;

namespace Fixel.Data.Models
{
    [Index(nameof(StatusHistoryId), IsUnique = true)]
    public class Approval
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public ApprovalMethod ApprovalMethod { get; set; }

        [Required]
        [MaxLength(FullNameMaxLength)]
        public string ApprovedBy { get; set; } = null!;

        [Required]
        public int StatusHistoryId { get; set; }

        [ForeignKey(nameof(StatusHistoryId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public StatusHistory StatusHistory { get; set; } = null!;
    }

    public enum ApprovalMethod
    {
        InPerson = 1,
        Phone = 2,
        Email = 3,
        Sms = 4
    }
}
