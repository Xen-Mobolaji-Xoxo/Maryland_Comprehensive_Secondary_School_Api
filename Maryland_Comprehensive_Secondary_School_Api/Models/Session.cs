using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Session
    {
        public long Session_Id { get; set; }
        [Required]
        public Guid Session_Guid { get; set; }
        [Required]
        public Guid Session_Hi_De {  get; set; }
        [Required]
        public string? Session_Name { get; set; }
        [Required]
        public DateTime Session_Creation_Time { get; set; }
        public DateTime Session_Last_Update_Time { get; set; }
        public ICollection<Class_Session_And_Term>? Class_Session_And_Terms { get; set; }
    }
}
