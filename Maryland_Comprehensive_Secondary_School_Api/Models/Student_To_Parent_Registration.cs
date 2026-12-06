using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Student_To_Parent_Registration
    {
        public long STPR_Id { get; set; }
        [Required]
        public Guid STPR_Guid { get; set; }
        [Required]
        public Guid STPR_Hi_De { get; set; }
        [Required]
        public Guid CST_Hi_De { get; set; }
        [Required]
        public long CST_Id { get; set; }
        [Required]
        public Guid Parent_Approval_Status_Hi_De { get; set; }
        [Required]
        public long Parent_Approval_Status_Id { get; set; }
        [Required]
        public Guid Student_Approval_Status_Hi_De { get; set; }
        [Required]
        public long Student_Approval_Status_Id { get; set; }
        [Required]
        public Guid Student_Hi_De { get; set; }
        [Required]
        public long Student_Id { get; set; }
        [Required]
        public Guid Parent_Hi_De { get; set; }
        [Required]
        public long Parent_Id { get; set;}
        [Required]
        public DateTime STPR_Creation_Time { get; set; }
        public DateTime STPR_Last_Update_Time { get; set; }
        //Navigation Properties Below
        public Parent? Parent { get; set; }
        public Student? Student { get; set; }
        public ICollection<Registered_Parent_Students>? Registered_Parent_Students { get; set; }
        public ICollection<Registered_Student_Parents>? Registered_Student_Parents { get; set; }
        public Class_Session_And_Term? Class_Session_And_Term { get; set; }
        public Status? Status { get; set; } 
    }
}
