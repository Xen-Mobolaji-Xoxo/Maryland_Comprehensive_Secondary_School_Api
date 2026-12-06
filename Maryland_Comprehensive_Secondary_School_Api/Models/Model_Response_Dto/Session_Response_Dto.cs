using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models.Model_Response_Dto
{
    public class Session_Response_Dto
    {
        public long Session_Id { get; set; }
        [Required]
        public long Session_Identity_Reference_Id { get; set; }
        [Required]
        public Guid Session_Hi_De { get; set; }
        [Required]
        public string? Session_Name { get; set; }
        [Required]
        public DateTime Session_Creation_Time { get; set; }
        public DateTime Session_Last_Update_Time { get; set; }
    }
}
