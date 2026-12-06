using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models.Model_Response_Dto
{
    public class Status_Response_Dto
    {
        public long Status_Id { get; set; }
        [Required]
        public Guid Status_Hi_De { get; set; }
        [Required]
        public long Status_Identity_Reference_Id { get; set; }
        [Required]
        public string? Status_Name { get; set; }
        [Required]
        public DateTime Status_Creation_Time { get; set; }
        public DateTime Status_Last_Update_Time { get; set; }
    }
}
