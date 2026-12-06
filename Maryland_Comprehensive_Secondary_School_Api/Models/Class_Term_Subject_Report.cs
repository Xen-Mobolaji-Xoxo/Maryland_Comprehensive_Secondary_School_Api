using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Class_Term_Subject_Report
    {
        public long CTSR_Id { get; set; }
        [Required]
        public Guid CTSR_Guid { get; set; }
        [Required]
        public Guid CTSR_Hi_De {  get; set; }
        [Required]
        public Guid CST_Hi_De { get; set; }
        [Required]
        public long CST_Id { get; set; }
        [Required]
        public Guid TTSCDG_Hi_De { get; set; }
        [Required]
        public long TTSCDG_Id { get; set; }
        [Required]
        public Guid TCAR_One_Hi_De { get; set; }
        [Required]
        public long TCAR_One_Id { get; set; }
        [Required]
        public Guid TCAR_Two_Hi_De { get; set; }
        [Required]
        public long TCAR_Two_Id { get; set; }
        [Required]
        public Guid Exam_Report_Hi_De { get; set; }
        [Required]
        public long Exam_Report_Id { get; set; }
        [Required]
        public Guid ECCLTS_Hi_De { get; set; }
        [Required]
        public long ECCLTS_Id { get; set; }
        [Required]
        public Guid ECLR_Hi_De { get; set; }
        [Required]
        public long ECLR_Id { get; set; }
        [Required]
        public Guid ECLA_Hi_De { get; set; }
        [Required]
        public long ECLA_Id { get; set; }
        [Required]
        public decimal Term_Subject_Total_Score_100 { get; set; }
        [Required]
        public DateTime CTSR_Creation_Time { get; set; }
        public DateTime CTSR_Last_Update_Time { get; set; }
        //Navigation Properties Below
        public Class_Session_And_Term? Class_Session_And_Term { get; set; }
        public Teacher_To_Stud_Class_And_Dept_Reg? Teacher_To_Stud_Class_And_Dept_Reg { get; set; }
        public Teacher_Continuous_Assessment_Report? Teacher_Continuous_Assessment_Report { get; set; }
        public Exam_Report? Exam_Report { get; set; }
        public ECC_Leader_To_Student_ExtraCurricular_Activity_Registration? ECC_Leader_To_Student_ExtraCurricular_Activity_Registration { get; set; }
        public ExtraCurricular_Leader_To_Student_Report? ExtraCurricular_Leader_To_Student_Report { get; set; }
        public ExtraCurricular_Leadership_Assignment? ExtraCurricular_Leadership_Assignment { get; set; }
        public ICollection<School_Overall_Class_Session_And_Term_Subject_Report>? School_Overall_Class_Session_And_Term_Subject_Report { get; set; }
        public ICollection<School_Overall_Class_Term_Subject_Report>? school_Overall_Class_Term_Subject_Report { get; set; }
    }
}
