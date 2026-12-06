using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Continuous_Assessment
    {
        public long CA_Id { get; set; }
        [Required]
        public Guid CA_Guid { get; set; }
        [Required]
        public Guid CA_Hi_De {  get; set; }
        [Required]
        public string? CA_Name { get; set; }
        [Required]
        public Guid CST_Hi_De { get; set; }
        [Required]
        public long CST_Id { get; set; }
        [Required]
        public DateTime CA_Creation_Time { get; set; }
        public DateTime CA_Last_Update_Time { get; set; }
        //Navigation Properties Below
        public Class_Session_And_Term? Class_Session_And_Term { get; set; }
        public ICollection<Teacher_Continuous_Assessment_Report>? Teacher_Continuous_Assessment_Report { get; set; }
    }
}
