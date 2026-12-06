using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models.Model_Response_Dto
{
    public class Subject_Response_Dto
    {
        public long Subject_Id { get; set; }
        [Required]
        public Guid Subject_Hi_De { get; set; }
        [Required]
        public long Subject_Identity_Reference_Id { get; set; }
        [Required]
        public string? Subject_Name { get; set; }
        [Required]
        public DateTime Subject_Creation_Time { get; set; }
        public DateTime Subject_Last_Update_Time { get; set; }
    }
}
