using System.ComponentModel.DataAnnotations;

namespace FX_Dtos
{
    public class CurrencySearchDto
    {
        public string? SearchTerm { get; set; }
        public bool? SelectedStatus { get; set; }
    }
    public class CurrencyItemDto
    {
        public int Currency_Id { get; set; }
        [Required]
        [StringLength(3)]
        public required string Currency_Code { get; set; }
        [StringLength(200)]
        public string? Currency_Name { get; set; }
        [Required]
        public required bool Is_Active { get; set; }
        [Required]
        public required int Created_By { get; set; }
        [Required]
        public required DateTime Created_Date { get; set; }
        public decimal? Rate { get; set; }
        public string? Rate_Date { get; set; }
        public bool? Is_Refresh_Rate { get; set; }
        public int? Updated_By { get; set; }
        public DateTime? Updated_Date { get; set; }
        public bool? Is_Delete { get; set; } // true, false, null
        public int? Deleted_By { get; set; }
        public DateTime? Deleted_Date { get; set; }
    }
}
