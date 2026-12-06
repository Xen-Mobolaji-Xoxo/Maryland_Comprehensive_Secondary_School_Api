using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Department
    {
        public long Department_Id { get; set; }
        [Required]
        public Guid Department_Guid { get; set; }
        [Required]
        public Guid Department_Hi_De {  get; set; }
        [Required]
        public string? Department_Name { get; set; }
        [Required]
        public string? Department_Description { get; set; }
        [Required]
        public DateTime Department_Creation_Date { get; set; }
        public DateTime Department_Last_Update_Time { get; set; }
        public ICollection<Department_Subject_Teacher>? Department_Subject_Teachers { get; set; }
    }
}
