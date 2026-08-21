using System.ComponentModel.DataAnnotations;

namespace FX_Data.Models
{
    public class TbCurrency
    {
        [Key]
        public int CurrencyId { get; set; }
        [Required]
        [StringLength(3)]
        public required string CurrencyCode { get; set; }
        [StringLength(200)]
        public string? CurrencyName { get; set; }
        [Required]
        public required bool IsActive { get; set; }
        [Required]
        public required int CreatedBy { get; set; }
        [Required]
        public required DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool? IsDelete { get; set; } // true, false, null
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
