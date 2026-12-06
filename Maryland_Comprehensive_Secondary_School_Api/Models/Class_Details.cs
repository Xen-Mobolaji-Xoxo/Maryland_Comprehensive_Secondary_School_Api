using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Class_Details
    {
        public long Class_Id { get; set; }
        [Required]
        public Guid Class_Guid { get; set; }
        [Required]
        public Guid Class_Hi_De {  get; set; }
        [Required]
        public string? Class_Name { get; set; }
        [Required]
        public DateTime Class_Creation_Time { get; set; }
        public DateTime Class_Last_Update_Time { get; set; }
        public ICollection<Class_Session_And_Term>? Class_Session_And_Terms { get; set; }
    }
}
