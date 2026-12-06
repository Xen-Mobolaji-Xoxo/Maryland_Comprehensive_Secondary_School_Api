using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class ExtraCurricular_Leadership_Assignment
    {
        public long ECLA_Id { get; set; }
        [Required]
        public Guid ECLA_Guid { get; set; }
        [Required]
        public Guid ECLA_Hi_De {  get; set; }
        [Required]
        public bool Is_Leader_A_Staff { get; set; }
        [Required]
        public bool Is_Co_Leader_A_Staff { get; set; }
        [Required]
        public Guid Set_Representatives_Approval_Status_Hi_De { get; set; }
        [Required]
        public long Set_Representatives_Approval_Status_Id {  get; set; }
        [Required]
        public Guid Admin_Approval_Status_Hi_De { get; set; }
        [Required]
        public long Admin_Approval_Status_Id { get; set; }
        [Required]
        public Guid ECC_Leader_Hi_De { get; set; }
        [Required]
        public long ECC_Leader_Id { get; set; }
        [Required]
        public Guid ECC_Co_Leader_Hi_De { get; set; }
        [Required]
        public long ECC_Co_Leader_Id { get; set; }
        [Required]
        public Guid ECC_Student_Team_Captain_Hi_De { get; set; }
        [Required]
        public long ECC_Student_Team_Captain_Id { get; set; }
        [Required]
        public Guid ECC_Student_Team_Captain_Assistant_Hi_De { get; set; }
        [Required]
        public long ECC_Student_Team_Captain_Assistant_Id { get; set; }
        [Required]
        public Guid ECC_Hi_De { get; set; }
        [Required]
        public long ECC_Id { get; set; }
        [Required]
        public string? ECC_Leader_Name { get; set; }
        [Required]
        public string? ECC_Co_Leader_Name { get; set; }
        [Required]
        public string? ECC_Student_Team_Captain_Name { get; set; }
        [Required]
        public string? ECC_Student_Team_Captain_Assistant_Name { get; set; }
        [Required]
        public DateTime ECLA_Creation_Time { get; set; }
        public DateTime ECLA_Last_Update_Time { get; set; }
        //Navigation Properties Below
        public ICollection<Class_Term_Subject_Report>? Class_Term_Subject_Reports { get; set; }
        public ICollection<ECC_Leader_To_Student_ExtraCurricular_Activity_Registration>? ECC_Leader_To_Student_ExtraCurricular_Activity_Registration { get; set; }
        public ICollection<ExtraCurricular_Leader_To_Student_Report>? ExtraCurricular_Leader_To_Student_Report { get; set; }
        public Status? Status { get; set; }
        public Staff_Id_To_Ecc_Leader_Id_Generation? Staff_Id_To_Ecc_Leader_Id_Generation { get; set; }
        public Student_Id_To_Ecc_Leader_Id_Generation? Student_Id_To_Ecc_Leader_Id_Generation { get; set; }
        public Staff_Id_To_Ecc_Co_Leader_Id_Generation? Staff_Id_To_Ecc_Co_Leader_Id_Generation { get; set; }
        public Student_Id_To_Ecc_Co_Leader_Id_Generation? Student_Id_To_Ecc_Co_Leader_Id_Generation { get; set; }
        public Student_Id_To_Ecc_Team_Captain_Id_Generation? Student_Id_To_Ecc_Team_Captain_Id_Generation { get; set; }
        public Student_Id_To_Ecc_Team_Captain_Assistant_Id_Generation? Student_Id_To_Ecc_Team_Captain_Assistant_Id_Generation { get; set; }
        public ExtraCurricular? ExtraCurricular { get; set; }
    }
}
