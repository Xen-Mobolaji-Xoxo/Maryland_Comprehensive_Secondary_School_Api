using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class ECC_Leader_To_Student_ExtraCurricular_Activity_Registration
    {
        public long ECCLTS_Id { get; set; }
        [Required]
        public Guid ECCLTS_Guid { get; set; }
        [Required]
        public Guid ECCLTS_Hi_De {  get; set; }
        [Required]
        public Guid CST_Hi_De { get; set; }
        [Required]
        public long CST_Id { get; set; }
        [Required]
        public Guid ECC_Leader_Hi_De { get; set; }
        [Required]
        public long ECC_Leader_Id { get; set; }
        [Required]
        public Guid Student_Hi_De { get; set; }
        [Required]
        public long Student_Id { get; set; }
        [Required]
        public Guid ECC_Leader_Approval_Status_Hi_De { get; set; }
        [Required]
        public long ECC_Leader_Approval_Status_Id { get; set; }
        [Required]
        public Guid Student_To_ECC_Leader_Approval_Status_Hi_De { get; set; }
        [Required]
        public long Student_To_ECC_Leader_Approval_Status_Id { get; set; }
        [Required]
        public string? ECC_Leader_To_Student_Note { get; set; }
        [Required]
        public string? Student_Reason_For_Joining_ECC_Note_To_Teacher { get; set; }
        [Required]
        public DateTime ECCLTS_Creation_Time { get; set; }
        public DateTime ECCLTS_Last_Update_Time { get; set; }
        //Navigation Properties Below
        public ICollection<Class_Term_Subject_Report>? Class_Term_Subject_Reports { get; set; }
        public Staff_Id_To_Ecc_Leader_Id_Generation? Staff_Id_To_Ecc_Leader_Id_Generation { get; set; }
        public Student_Id_To_Ecc_Leader_Id_Generation? Student_Id_To_Ecc_Leader_Id_Generation { get; set; }
        public Student? Student { get; set; }
        public Class_Session_And_Term? Class_Session_And_Term { get; set; }
        public Status? Status { get; set; }
        public ExtraCurricular_Leadership_Assignment? ExtraCurricular_Leadership_Assignment { get; set; }
        public ICollection<ExtraCurricular_Leader_To_Student_Report>? ExtraCurricular_Leader_To_Student_Report { get; set; }
    }
}
