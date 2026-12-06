using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Teacher_Continuous_Assessment_Report
    {
        public long TCAR_Id { get; set; }
        [Required]
        public Guid TCAR_Guid { get; set; }
        [Required]
        public Guid TCAR_Hi_De {  get; set; }
        [Required]
        public Guid CA_Hi_De { get; set; }
        [Required]
        public long CA_Id { get; set; }
        [Required]
        public Guid TTSCDG_Hi_De { get; set; }
        [Required]
        public long TTSCDG_Id { get; set; }
        [Required]
        public decimal ClassWork_Score_40 { get; set; }
        [Required]
        public decimal Assignment_Score_40 { get; set; }
        [Required]
        public decimal Test_Score_20 { get; set; }
        [Required]
        public decimal CA_Score_20 { get; set; }
        [Required]
        public DateTime TCAR_Creation_Time {  get; set; }
        public DateTime TCAR_Last_Update_Time { get; set; }
        //Navigation Properties Below
        public ICollection<Class_Term_Subject_Report>? Class_Term_Subject_Reports { get; set; }
        public ICollection<School_Continuous_Assessment_Report>? School_Continuous_Assessment_Report { get; set; }
        public Continuous_Assessment? Continuous_Assessment { get; set; }
        public Teacher_To_Stud_Class_And_Dept_Reg? Teacher_To_Stud_Class_And_Dept_Reg { get; set; }

    }
}
