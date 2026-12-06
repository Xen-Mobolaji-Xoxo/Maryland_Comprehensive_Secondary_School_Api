using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class School_Overall_Class_Session_And_Term_Subject_Report
    {
        public long SOCSTSR_Id { get; set; }
        [Required]
        public Guid SOCSTSR_Guid { get; set; }
        [Required]
        public Guid SOCSTSR_Hi_De { get; set; }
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
        public string? Exam_Name_One { get; set; }
        [Required]
        public string? Exam_Name_Two { get; set; }
        [Required]
        public string? Exam_Name_Three { get; set; }
        [Required]
        public decimal Exam_Student_Score_One_60 { get; set; }
        [Required]
        public decimal Exam_Student_Score_Two_60 { get; set; }
        [Required]
        public decimal Exam_Student_Score_Three_60 { get; set; }
        [Required]
        public string? Session_Name_One { get; set; }
        [Required]
        public string? Session_Name_Two { get; set; }
        [Required]
        public string? Session_Name_Three { get; set; }
        [Required]
        public string? Term_Name_One { get; set; }
        [Required]
        public string? Term_Name_Two { get; set; }
        [Required]
        public string? Term_Name_Three { get; set; }
        [Required]
        public Guid CTSR_One_Hi_De { get; set; }
        [Required]
        public long CTSR_One_Id { get; set; }
        [Required]
        public Guid CTSR_Two_Hi_De { get; set; }
        [Required]
        public long CTSR_Two_Id { get; set; }
        [Required]
        public Guid CTSR_Three_Hi_De { get; set; }
        [Required]
        public long CTSR_Three_Id { get; set; }
        [Required]
        public decimal TN1_CA_Score_One_20 { get; set; }
        [Required]
        public string? TN1_CA_Name_One { get; set; }
        [Required]
        public decimal TN1_CA_Score_Two_20 { get; set; }
        [Required]
        public string? TN1_CA_Name_Two { get; set; }
        [Required]
        public decimal TN2_CA_Score_One_20 { get; set; }
        [Required]
        public string? TN2_CA_Name_One { get; set; }
        [Required]
        public decimal TN2_CA_Score_Two_20 { get; set; }
        [Required]
        public string? TN2_CA_Name_Two { get; set; }
        [Required]
        public decimal TN3_CA_Score_One_20 { get; set; }
        [Required]
        public string? TN3_CA_Name_One { get; set; }
        [Required]
        public decimal TN3_CA_Score_Two_20 { get; set; }
        [Required]
        public string? T31_CA_Name_Two { get; set; }
        [Required]
        public decimal TN1_Subject_Total_Score_100 { get; set; }
        [Required]
        public decimal TN2_Subject_Total_Score_100 { get; set; }
        [Required]
        public decimal TN3_Subject_Total_score_100 { get; set; }
        [Required]
        public Guid TTSCDG_Hi_De { get; set; }
        [Required]
        public long TTSCDG_Id { get; set; }
        [Required]
        public decimal TN1_Student_ExtraCurricular_Activity_Score_100 { get; set; }
        [Required]
        public decimal TN2_Student_ExtraCurricular_Activity_Score_100 { get; set; }
        [Required]
        public decimal TN3_Student_ExtraCurricular_Activity_Score_100 { get; set; }
        [Required]
        public string? TN1_ECC_Name { get; set; }
        [Required]
        public string? TN2_ECC_Name { get; set; }
        [Required]
        public string? TN3_ECC_Name { get; set; }
        [Required]
        public decimal TN1_Total_Awards { get; set; }
        [Required]
        public decimal TN2_Total_Awards { get; set; }
        [Required]
        public decimal TN3_Total_Awards { get; set; }
        [Required]
        public string? TN1_ECC_Activity_Role_Name { get; set; }
        [Required]
        public string? TN2_ECC_Activity_Role_Name { get; set; }
        [Required]
        public string? TN3_ECC_Activity_Role_Name { get; set; }
        [Required]
        public string? School_Branch_Name { get; set; }
        [Required]
        public DateTime SOCSTSR_Creation_Time { get; set; }
        public DateTime SOCSTSR_Last_Update_Time { get; set; }
        //Navigation Properties Below
        public Class_Session_And_Term? Class_Session_And_Term { get; set; }
        public Registered_Student_Parents? Registered_Student_Parents { get; set; }
        public Class_Term_Subject_Report? Class_Term_Subject_Report { get; set; }
        public Teacher_To_Stud_Class_And_Dept_Reg? Teacher_To_Stud_Class_And_Dept_Reg { get; set; }
    }
}
