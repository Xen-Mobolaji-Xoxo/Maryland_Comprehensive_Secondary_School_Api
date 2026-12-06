using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Student_Subject_Replacement_Request
    {
        public long Subj_Replacement_Request_Id { get; set; }
        [Required]
        public Guid Subj_Replacement_Request_Guid { get; set; }
        [Required]
        public Guid Subj_Replacement_Request_Hi_De {  get; set; }
        [Required]
        public Guid Admin_Approval_Status_Hi_De { get; set; }
        [Required]
        public long Admin_Approval_Status_Id { get; set; }
        [Required]
        public Guid Student_Approval_Status_Hi_De { get; set; }
        [Required]
        public long Student_Approval_Status_Id { get; set; }
        [Required]
        public string? Stud_Subj_Replacement_Description { get; set; }
        [Required]
        public DateTime Subj_Replacement_Request_Creation_Time { get; set; }
        [Required]
        public DateTime Subj_Replacement_Request_Last_Update_Time { get; set; }
        [Required]
        public Guid TTSCDG_Hi_De_To_Remove { get; set; }
        [Required]
        public long TTSCDG_Id_To_Remove { get; set; }
        [Required]
        public Guid TTSCDG_Hi_De_To_Add { get; set; }
        [Required]
        public long TTSCDG_Id_To_Add { get; set; }
        [Required]
        public int Subject_Replacement_Request_Count { get; set; }
        //Navigation Properties Below
        public Status? Status { get; set; }
        public Teacher_To_Stud_Class_And_Dept_Reg? Teacher_To_Stud_Class_And_Dept_Reg { get; set; }
    }
}
