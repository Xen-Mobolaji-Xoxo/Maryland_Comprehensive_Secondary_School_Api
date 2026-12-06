using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models.Model_Dto
{
    public class Session_Dto
    {
        [Required]
        public string? Session_Name { get; set; }
    }
}
