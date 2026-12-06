using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Subject
    {
        public long Subject_Id { get; set; }
        [Required]
        public Guid Subject_Guid { get; set; }
        [Required]
        public Guid Subject_Hi_De {  get; set; }
        [Required]
        public string? Subject_Name { get; set; }
        [Required]
        public DateTime Subject_Creation_Time { get; set; }
        public DateTime Subject_Last_Update_Time { get; set; }
        public ICollection<Department_Subject_Teacher>? Department_Subject_Teachers { get; set; }
    }
}
