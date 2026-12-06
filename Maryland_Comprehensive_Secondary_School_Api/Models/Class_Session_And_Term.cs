using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Class_Session_And_Term
    {
        public long CST_Id { get; set; }
        [Required]
        public Guid CST_Guid { get; set; }
        [Required]
        public Guid CST_Hi_De {  get; set; }
        [Required]
        public Guid Class_Hi_De { get; set; }
        [Required]
        public long Class_Id { get; set; }
        [Required]
        public Guid Term_Hi_De { get; set; }
        [Required]
        public long Term_Id { get; set; }
        [Required]
        public Guid Session_Hi_De { get; set; }
        [Required]
        public long Session_Id { get; set; }
        [Required]
        public DateTime CST_Creation_Time { get; set; }
        public DateTime CST_Last_Update_Time { get; set; }
        //Navigation Properties Below
        public Class_Details? class_Details { get; set; }
        public Session? Sessions { get; set; }
        public Term? Terms { get; set; }
        public ICollection<Class_Term_Subject_Report>? Class_Term_Subject_Reports { get; set; }
        public ICollection<Continuous_Assessment>? Continuous_Assessment { get; set;}
        public ICollection<ECC_Leader_To_Student_ExtraCurricular_Activity_Registration>? ECC_Leader_To_Student_ExtraCurricular_Activity_Registration { get; set; }
        public ICollection<Exam>? Exam { get; set; }
        public ICollection<ExtraCurricular_Leader_To_Student_Report>? ExtraCurricular_Leader_To_Student_Report { get; set; }
        public ICollection<School_Continuous_Assessment_Report>? School_Continuous_Assessment_Report { get; set; }
        public ICollection<School_Exam_Report>? School_Exam_Report { get; set; }
        public ICollection<School_Overall_Class_Session_And_Term_Subject_Report>? School_Overall_Class_Session_And_Term_Subject_Report { get; set; }
        public ICollection<School_Overall_Class_Term_Subject_Report>? school_Overall_Class_Term_Subject_Report { get; set; }
        public ICollection<Student_To_Parent_Registration>? Student_To_Parent_Registration { get; set; }

    }
}
