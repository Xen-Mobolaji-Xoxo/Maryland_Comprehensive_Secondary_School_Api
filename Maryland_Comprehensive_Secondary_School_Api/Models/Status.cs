using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Status
    {
        public long Status_Id { get; set; }
        [Required]
        public Guid Status_Guid { get; set; }
        [Required]
        public Guid Status_Hi_De {  get; set; }
        [Required]
        public string? Status_Name { get; set; }
        [Required]
        public DateTime Status_Creation_Time { get; set; }
        public DateTime Status_Last_Update_Time { get; set; }
        //Navigation Properties Below
        public ICollection<ECC_Leader_To_Student_ExtraCurricular_Activity_Registration>? ECC_Leader_To_Student_ExtraCurricular_Activity_Registration { get; set; }
        public ICollection<ExtraCurricular_Leadership_Assignment>? ExtraCurricular_Leadership_Assignment { get; set; }
        public ICollection<Student_Subject_Replacement_Request>? Student_Subject_Replacement_Request { get; set; }
        public ICollection<Student_Subject_Withdrawal_Request>? Student_Subject_Withdrawal_Request { get; set; }
        public ICollection<Student_To_Parent_Registration>? Student_To_Parent_Registration { get; set; }
        public ICollection<Teacher_To_Stud_Class_And_Dept_Reg>? Teacher_To_Stud_Class_And_Dept_Reg { get; set; }
    }
}
