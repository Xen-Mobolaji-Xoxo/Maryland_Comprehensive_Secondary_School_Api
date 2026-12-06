using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Exam
    {
        public long Exam_Id { get; set; }
        [Required]
        public Guid Exam_Guid { get; set; }
        [Required]
        public Guid Exam_Hi_De {  get; set; }
        [Required]
        public string? Exam_Name { get; set; }
        [Required]
        public Guid CST_Hi_De { get; set;}
        [Required]
        public long CST_Id { get; set; }
        [Required]
        public DateTime Exam_Creation_Time { get; set; }
        public DateTime Exam_Last_Update_Time { get; set; }
        //Navigation Properties Below
        public Class_Session_And_Term? Class_Session_And_Term { get; set; }
        public ICollection<Exam_Report>? Exam_Report { get; set;}
    }
}
