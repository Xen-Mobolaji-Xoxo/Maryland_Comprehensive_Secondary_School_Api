using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models.Model_Dto
{
    public class Status_Dto
    {
        [Required]
        public string? Status_Name { get; set; }
    }
}
