using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Teacher_To_Stud_Class_And_Dept_Reg
    {
        public long TTSCDG_Id { get; set; }
        [Required]
        public Guid TTSCDG_Guid { get; set; }
        [Required]
        public Guid TTSCDG_Hi_De {  get; set; }
        [Required]
        public Guid Dept_Subj_Hi_De { get; set; }
        [Required]
        public long Dept_Subj_Id { get; set; }
        [Required]
        public Guid Teacher_Approval_Status_Hi_De { get; set; }
        [Required]
        public long Teacher_Approval_Status_Id { get; set; }
        [Required]
        public Guid Student_Approval_Status_Hi_De { get; set; }
        [Required]
        public long Student_Approval_Status_Id { get; set; }
        [Required]
        public string? Teacher_To_Student_Note { get; set; }
        [Required]
        public string? Stud_Reason_For_Joining_Class_To_Teacher { get; set; }
        [Required]
        public DateTime TTSCDG_Creation_Time { get; set; }
        public DateTime TTSCDG_Last_Update_Time { get; set; }
        [Required]
        public bool Is_Subject_Withdrawn { get; set; }
        [Required]
        public bool Is_Subject_Replaced {  get; set; }
        [Required]
        public bool Has_Subj_Undergone_Replacement_For_Different_Subj {  get; set; }
        [Required]
        public Guid Teacher_Hi_De {  get; set; }
        [Required]
        public long Teacher_Id { get; set; }
        [Required]
        public Guid Student_Hi_De { get; set; }
        [Required]
        public long Student_Id { get; set; }
        //Navigation Properties Below
        public ICollection<Class_Term_Subject_Report>? Class_Term_Subject_Reports { get; set; }
        public ICollection<Exam_Report>? Exam_Report { get; set;}
        public ICollection<School_Continuous_Assessment_Report>? School_Continuous_Assessment_Report { get; set; }
        public ICollection<School_Exam_Report>? School_Exam_Report { get; set; }
        public ICollection<School_Overall_Class_Session_And_Term_Subject_Report>? School_Overall_Class_Session_And_Term_Subject_Report { get; set; }
        public ICollection<School_Overall_Class_Term_Subject_Report>? school_Overall_Class_Term_Subject_Report { get; set; }
        public ICollection<Student_Subject_Replacement_Request>? Student_Subject_Replacement_Request { get; set; }
        public ICollection<Student_Subject_Withdrawal_Request>? Student_Subject_Withdrawal_Request { get; set; }
        public ICollection<Teacher_Continuous_Assessment_Report>? Teacher_Continuous_Assessment_Report { get; set; }
        public Department_Subject_Teacher? Department_Subject_Teacher { get; set; }
        public Staff_To_Teacher_Id_Generation? Staff_To_Teacher_Id_Generation { get; set; }
        public Student? Student { get; set; }
        public Status? Status { get; set; }
    }
}
