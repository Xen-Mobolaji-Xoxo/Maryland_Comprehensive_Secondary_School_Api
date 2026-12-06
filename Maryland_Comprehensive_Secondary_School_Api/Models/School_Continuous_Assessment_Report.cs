using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class School_Continuous_Assessment_Report
    {
        public long SCAR_Id { get; set; }
        [Required]
        public Guid SCAR_Guid { get; set; }
        [Required]
        public Guid SCAR_Hi_De { get; set; }
        [Required]
        public Guid TCAR_Hi_De { get; set; }
        [Required]
        public long TCAR_Id { get; set; }
        [Required]
        public Guid TTSCDG_Hi_De { get; set; }
        [Required]
        public long TTSCDG_Id { get; set; }
        [Required]
        public Guid CST_Hi_De { get; set; }
        [Required]
        public long CST_Id { get; set; }
        [Required]
        public string? Teacher_Name { get; set; }
        [Required]
        public string? Subject_Name { get; set; }
        [Required]
        public string? Student_Name { get; set; }
        [Required]
        public string? Department_Name { get; set; }
        [Required]
        public string? Continuous_Assessment_Name { get; set; }
        [Required]
        public string? Class_Name { get; set; }
        [Required]
        public string? Session_Name { get; set; }
        [Required]
        public string? Term_Name { get; set; }
        [Required]
        public decimal Class_Work_Score_40 { get; set; }
        [Required]
        public decimal Assignment_Score_40 { get; set; }
        [Required]
        public decimal Test_Score_20 { get; set; }
        [Required]
        public decimal CA_Score_20 { get; set; }
        [Required]
        public long RSP_Id { get; set; }
        [Required]
        public Guid RSP_Hi_De {  get; set; }
        [Required]
        public DateTime SCAR_Creation_Time {  get; set; }
        public DateTime SCAR_Last_Update_Time { get; set; }
        //Navigation Properties Below
        public Teacher_Continuous_Assessment_Report? Teacher_Continuous_Assessment_Report { get; set; }
        public Teacher_To_Stud_Class_And_Dept_Reg? Teacher_To_Stud_Class_And_Dept_Reg { get; set; }
        public Class_Session_And_Term? Class_Session_And_Term { get; set; }
        public Registered_Student_Parents? Registered_Student_Parents { get; set; }
    }
}
