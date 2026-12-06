using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class School_Exam_Report
    {
        public long School_Exam_Report_Id { get; set; }
        [Required]
        public Guid School_Exam_Report_Guid { get; set; }
        [Required]
        public Guid School_Exam_Report_Hi_De {  get; set; }
        [Required]
        public Guid CST_Hi_De { get; set; }
        [Required]
        public long CST_Id { get; set; }
        [Required]
        public Guid Exam_Report_Hi_De { get; set; }
        [Required]
        public long Exam_Report_Id { get; set; }
        [Required]
        public long RSP_Id { get; set; }
        [Required]
        public Guid RSP_Hi_De { get; set; }
        [Required]
        public string? Teacher_Name { get; set; }
        [Required]
        public string? Subject_Name { get; set; }
        [Required]
        public string? Student_Name { get; set; }
        [Required]
        public string? Department_Name { get; set; }
        [Required]
        public string? Class_Name { get; set; }
        [Required]
        public string? Exam_Name { get; set; }
        [Required]
        public decimal Exam_Student_Score_60 { get; set; }
        [Required]
        public string? Session_Name { get; set; }
        [Required]
        public string? Term_Name { get; set; }
        [Required]
        public Guid TTSCDG_Hi_De { get; set; }
        [Required]
        public long TTSCDG_Id {  get; set; }
        [Required]
        public DateTime School_Exam_Report_Creation_Time { get; set; }
        public DateTime School_Exam_Report_Last_Update_Time { get; set; }
        //Navigation Properties Below
        public Class_Session_And_Term? Class_Session_And_Term { get; set; }
        public Exam_Report? Exam_Report { get; set; }
        public Registered_Student_Parents? Registered_Student_Parents { get; set; }
        public Teacher_To_Stud_Class_And_Dept_Reg? Teacher_To_Stud_Class_And_Dept_Reg { get; set; }
    }
}
