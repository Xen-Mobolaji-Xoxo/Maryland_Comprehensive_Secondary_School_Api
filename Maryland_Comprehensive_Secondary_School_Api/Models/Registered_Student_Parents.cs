using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Registered_Student_Parents
    {
        [Key]
        public long RSP_Id { get; set; }
        [Required]
        public Guid RSP_Guid { get; set; }
        [Required]
        public Guid RSP_Hi_De { get; set; }
        [Required]
        public long Student_Id { get; set; }
        [Required]
        public Guid Student_Hi_De { get; set; }
        [Required]
        public long STPR_One_Id { get; set; }
        [Required]
        public Guid STPR_One_Hi_De { get; set; }
        [Required]
        public long Parent_One_Id {get; set;}
        [Required]
        public Guid Parent_One_Hi_De { get; set;}
        [Required]
        public long STPR_Two_Id { get; set; }
        [Required]
        public Guid STPR_Two_Hi_De { get; set; }
        [Required]
        public long Parent_Two_Id { get; set; }
        [Required]
        public Guid Parent_Two_Hi_De { get; set; }
        [Required]
        public long STPR_Three_Id { get; set; }
        [Required]
        public Guid STPR_Three_Hi_De { get; set; }
        [Required]
        public long Parent_Three_Id { get; set; }
        [Required]
        public Guid Parent_Three_Hi_De { get; set; }
        [Required]
        public long STPR_Four_Id { get; set; }
        [Required]
        public Guid STPR_Four_Hi_De { get; set; }
        [Required]
        public long Parent_Four_Id { get; set; }
        [Required]
        public Guid Parent_Four_Hi_De { get; set; }
        [Required]
        public long STPR_Five_Id { get; set; }
        [Required]
        public Guid STPR_Five_Hi_De { get; set; }
        [Required]
        public long Parent_Five_Id { get; set; }
        [Required]
        public Guid Parent_Five_Hi_De { get; set; }
        [Required]
        public DateTime RSP_Creation_Time { get; set; }
        public DateTime RSP_Last_Update_Time { get; set;}
        //Navigation Properties Below
        public Student? Student { get; set; }
        public Student_To_Parent_Registration? Student_To_Parent_Registration { get; set; }
        public Parent? Parent { get; set; }
        public ICollection<School_Continuous_Assessment_Report>? School_Continuous_Assessment_Report { get; set; }
        public ICollection<School_Exam_Report>? School_Exam_Report { get; set; }
        public ICollection<School_Overall_Class_Session_And_Term_Subject_Report>? School_Overall_Class_Session_And_Term_Subject_Report { get; set; }
        public ICollection<School_Overall_Class_Term_Subject_Report>? school_Overall_Class_Term_Subject_Report { get; set; }

    }
}
