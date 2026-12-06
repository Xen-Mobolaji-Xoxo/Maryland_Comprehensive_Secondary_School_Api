using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models.Model_Dto
{
    public class Class_Details_Dto
    {
        [Required]
        public string? Class_Name { get; set; }
    }
}
