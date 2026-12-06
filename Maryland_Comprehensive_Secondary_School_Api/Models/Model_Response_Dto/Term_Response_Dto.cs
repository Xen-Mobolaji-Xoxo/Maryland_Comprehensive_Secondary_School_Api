using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models.Model_Response_Dto
{
    public class Term_Response_Dto
    {
        public long Term_Id { get; set; }
        [Required]
        public long Term_Identity_Reference_Id { get; set; }
        [Required]
        public Guid Term_Hi_De { get; set; }
        [Required]
        public string? Term_Name { get; set; }
        [Required]
        public DateTime Term_Creation_Time { get; set; }
        public DateTime Term_Last_Update_Time { get; set; }

    }
}
