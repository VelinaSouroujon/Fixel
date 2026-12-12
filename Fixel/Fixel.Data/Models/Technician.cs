using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using static Fixel.Common.Constants.Validation.CommonConstants;

namespace Fixel.Data.Models
{
    [Index(nameof(Email), IsUnique = true)]
    public class Technician
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(FirstNameMaxLength)]
        public string FirstName { get; set; } = null!;

        [Required]
        [MaxLength(LastNameMaxLength)]
        public string LastName { get; set; } = null!;

        [Required]
        [MaxLength(EmailMaxLength)]
        public string Email { get; set; } = null!;

        [Required]
        [MaxLength(PhoneNumberMaxLength)]
        public string PhoneNumber { get; set; } = null!;

        [Required]
        public bool IsActive { get; set; }

        public ICollection<RepairTicket> RepairTickets { get; set; } = new List<RepairTicket>();

        public ICollection<TechnicianSpecialty> Specialties { get; set; } = new List<TechnicianSpecialty>();
    }
}
