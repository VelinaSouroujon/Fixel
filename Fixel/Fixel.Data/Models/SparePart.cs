using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

using static Fixel.Common.Constants.Validation.SparePartConstants;
using static Fixel.Data.Common.Constants;

namespace Fixel.Data.Models
{
    [Index(nameof(StockCode), IsUnique = true)]
    public class SparePart
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(StockCodeMaxLength)]
        public string StockCode { get; set; } = null!;

        [Required]
        [MaxLength(NameMaxLength)]
        public string Name { get; set; } = null!;

        [MaxLength(DescriptionMaxLength)]
        public string? Description { get; set; }

        [Required]
        [Precision(DefaultPrecision, DefaultScale)]
        public decimal PurchaseCost { get; set; }

        [Required]
        [Precision(DefaultPrecision, DefaultScale)]
        public decimal SellingPrice { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public int ReorderLevel { get; set; }

        [Required]
        public bool Discontinued { get; set; }

        public ICollection<SparePartDeviceType> DeviceTypes { get; set; } = new List<SparePartDeviceType>();

        public ICollection<RepairTicketSparePart> RepairTicketSpareParts { get; set; } =
            new List<RepairTicketSparePart>();
    }
}
