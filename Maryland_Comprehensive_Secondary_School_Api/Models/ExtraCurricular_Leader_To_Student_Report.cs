using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class ExtraCurricular_Leader_To_Student_Report
    {
        public long ECLR_Id { get; set; }
        [Required]
        public Guid ECLR_Guid { get; set; }
        [Required]
        public Guid ECLR_Hi_De {  get; set; }
        [Required]
        public decimal Student_Performance_100 { get; set; }
        [Required]
        public decimal Student_Resolve_100 { get; set; }
        [Required]
        public decimal Student_Participation_100 { get; set; }
        [Required]
        public decimal Student_Attendance_Score_100 { get; set; }
        [Required]
        public decimal Student_ExtraCurricular_Average_Score_100 {  get; set; }
        [Required]
        public decimal Total_Awards {  get; set; }
        [Required]
        public Guid CST_Hi_De { get; set;}
        [Required]
        public long CST_Id { get; set; }
        [Required]
        public string? Leaders_Comment_On_Student { get; set; }
        [Required]
        public Guid ECLA_Hi_De { get; set; }
        [Required]
        public long ECLA_Id { get; set; }
        [Required]
        public Guid ECCLTS_Hi_De { get; set;}
        [Required]
        public long ECCLTS_Id { get;set;}
        [Required]
        public DateTime ECLR_Creation_Time { get; set; }
        public DateTime ECLR_Last_Update_Time { get; set; }
        //Navigation Properties Below
        public ICollection<Class_Term_Subject_Report>? Class_Term_Subject_Reports { get; set; }
        public Class_Session_And_Term? Class_Session_And_Term { get; set; }
        public ExtraCurricular_Leadership_Assignment? ExtraCurricular_Leadership_Assignment { get; set; }
        public ECC_Leader_To_Student_ExtraCurricular_Activity_Registration? ECC_Leader_To_Student_ExtraCurricular_Activity_Registration { get; set; }

    }
}
