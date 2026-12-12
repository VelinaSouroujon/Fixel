using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using static Fixel.Common.Constants.Validation.RepairTicketConstants;

namespace Fixel.Data.Models
{
    [Index(nameof(ReferenceNumber), IsUnique = true)]
    public class RepairTicket
    {
        [Key]
        public int Id { get; set; }

        public string ReferenceNumber { get; set; } = null!;

        [Required]
        public DateTime IntakeDate { get; set; }

        [Required]
        [MaxLength(ConditionDescriptionMaxLength)]
        public string ConditionDescription { get; set; } = null!;

        [Required]
        [MaxLength(ReportedProblemMaxLength)]
        public string ReportedProblem { get; set; } = null!;

        [Required]
        public RepairPriority Priority { get; set; }

        public DateOnly? ExpectedCompletionDate { get; set; }

        [Required]
        public RepairStatus Status { get; set; }

        [Required]
        public int DeviceId { get; set; }

        [ForeignKey(nameof(DeviceId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public Device Device { get; set; } = null!;

        public int? AssignedTechnicianId { get; set; }

        [ForeignKey(nameof(AssignedTechnicianId))]
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public Technician? AssignedTechnician { get; set; }

        public Pricing? Pricing { get; set; }

        public DiagnosticFee? DiagnosticFee { get; set; }

        public ICollection<Test> Tests { get; set; } = new List<Test>();

        public ICollection<Payment> Payments { get; set; } = new List<Payment>();

        public ICollection<RepairTicketSparePart> RepairTicketSpareParts { get; set; } =
            new List<RepairTicketSparePart>();

        public ICollection<StatusHistory> StatusHistories { get; set; } = new List<StatusHistory>();

        public Warranty? Warranty { get; set; }

        public DeviceCollection? DeviceCollection { get; set; }
    }

    public enum RepairPriority
    {
        Low = 1,
        Normal = 2,
        High = 3,
        Urgent = 4
    }

    public enum RepairStatus
    {
        Received = 1,
        Diagnosing = 2,
        AwaitingApproval = 3,
        Approved = 4,
        WaitingForParts = 5,
        InRepair = 6,
        Testing = 7,
        ReadyForCollection = 8,
        Collected = 9,
        Declined = 10,
        Unrepairable = 11,
        Cancelled = 12
    }
}
