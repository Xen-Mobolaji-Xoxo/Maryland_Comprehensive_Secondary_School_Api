using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models.Model_Response_Dto
{
    public class Class_Details_Response_Dto
    {
        public long Class_Id { get; set; }
        [Required]
        public long Class_Identity_Reference_Id { get; set; }
        [Required]
        public Guid Class_Hi_De { get; set; }
        [Required]
        public string? Class_Name { get; set; }
        [Required]
        public DateTime Class_Creation_Time { get; set; }
        public DateTime Class_Last_Update_Time { get; set; }
    }
}
