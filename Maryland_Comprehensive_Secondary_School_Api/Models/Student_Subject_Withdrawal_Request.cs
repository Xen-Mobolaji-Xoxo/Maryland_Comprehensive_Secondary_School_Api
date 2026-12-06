using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Student_Subject_Withdrawal_Request
    {
        public long Withdrawal_Request_Id { get; set; }
        [Required]
        public Guid Withdrawal_Request_Guid { get; set; }
        [Required]  
        public Guid Withdrawal_Request_Hi_De {  get; set; }
        [Required]
        public Guid Admin_Approval_Status_Hi_De { get; set; }
        [Required]
        public long Admin_Approval_Status_Id { get; set; }
        [Required]
        public Guid Student_Approval_Status_Hi_De { get; set; }
        [Required]
        public long Student_Approval_Status_Id { get; set; }
        [Required]
        public string? Stud_Subj_Drop_Description { get; set; }
        [Required]
        public DateTime Withdrawal_Request_Creation_Datetime { get; set; }
        public DateTime Withdrawal_Request_Last_Update_Time { get; set; }
        [Required]
        public Guid TTSCDG_Hi_De_To_Drop {  get; set; }
        [Required]
        public long TTSCDG_Id_To_Drop { get; set; }
        [Required]
        public int Subject_Withdrawal_Request_Count { get; set; }
        //Navigation Properties Below
        public Status? Status { get; set; }
        public Teacher_To_Stud_Class_And_Dept_Reg? Teacher_To_Stud_Class_And_Dept_Reg { get; set; }
    }
}
