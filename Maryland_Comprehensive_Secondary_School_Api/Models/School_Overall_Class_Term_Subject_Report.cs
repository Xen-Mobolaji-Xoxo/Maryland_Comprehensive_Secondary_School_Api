using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class School_Overall_Class_Term_Subject_Report
    {
        public long SOCTSR_Id { get; set; }
        [Required]
        public Guid SOCTSR_Guid { get; set; }
        [Required]
        public Guid SOCTSR_Hi_De {  get; set; }
        [Required]
        public Guid CTSR_Hi_De { get; set; }
        [Required]
        public long CTSR_Id { get; set; }
        [Required]
        public Guid CST_Hi_De { get; set; }
        [Required]
        public long CST_Id { get; set; }
        [Required]
        public long RSP_Id { get; set; }
        [Required]
        public Guid RSP_Hi_De { get; set; }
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
        public decimal Classwork_Score_One_40 { get; set; }
        [Required]
        public decimal Assignment_Score_One_40 { get; set; }
        [Required]
        public decimal Test_Score_One_20 { get; set; }
        [Required]
        public decimal CA_Score_One_20 { get; set; }
        [Required]
        public string? CA_Name_One {  get; set; }
        [Required]
        public decimal Classwork_Score_Two_40 { get; set; }
        [Required]
        public decimal Assignment_Score_Two_40 { get; set; }
        [Required]
        public decimal Test_Score_Two_20 { get; set; }
        [Required]
        public decimal CA_Score_Two_20 { get; set; }
        [Required]
        public string? CA_Name_Two { get; set; }
        [Required]
        public Guid TTSCDG_Hi_De {  get; set; }
        [Required]
        public long TTSCDG_Id { get; set; }
        [Required]
        public decimal ECC_Student_Performance_100 { get; set; }
        [Required]
        public decimal ECC_Student_Resolve_100 { get; set; }
        [Required]
        public decimal ECC_Student_Participation_100 { get; set; }
        [Required]
        public decimal ECC_Student_Attendance_Score_100 { get; set; }
        [Required]
        public decimal Term_Student_ExtraCurricular_Activity_Score_100 {  get; set; }
        [Required]
        public decimal ECC_Total_Awards {  get; set; }
        [Required]
        public string? Leaders_Comment_On_Student { get; set; }
        [Required]
        public string? School_Branch_Name { get; set; }
        [Required]
        public decimal Term_Subject_Total_Score_100 { get; set; }
        [Required]
        public string? ECC_Name {  get; set; }
        [Required]
        public DateTime SOCTSR_Creation_Time { get; set; }
        public DateTime SOCTSR_Last_Update_Time { get; set; }
        [Required]
        public string? ECC_Acitivity_Role {  get; set; }
        //Navigation Properties Below
        public Class_Term_Subject_Report? Class_Term_Subject_Report { get; set; }
        public Class_Session_And_Term? Class_Session_And_Term { get; set; }
        public Registered_Student_Parents? Registered_Student_Parents { get; set; }
        public Teacher_To_Stud_Class_And_Dept_Reg? Teacher_To_Stud_Class_And_Dept_Reg { get; set; }
    }
}
