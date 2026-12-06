using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models.Model_Dto
{
    public class Term_Dto
    {
        [Required]
        public string? Term_Name { get; set; }
    }
}
