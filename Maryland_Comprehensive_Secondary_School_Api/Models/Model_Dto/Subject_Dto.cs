using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models.Model_Dto
{
    public class Subject_Dto
    {
        [Required]
        public string? Subject_Name { get; set; }
    }
}
