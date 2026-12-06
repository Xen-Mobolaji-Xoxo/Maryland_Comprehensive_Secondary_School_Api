namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Exam_Report
    {
        public long Exam_Report_Id { get; set; }
        public Guid Exam_Report_Guid { get; set; }
        public Guid Exam_Report_Hi_De {  get; set; }
        public Guid Exam_Hi_De { get; set; }
        public long Exam_Id { get; set; }
        public Guid TTSCDG_Hi_De { get; set; }
        public long TTSCDG_Id { get; set; }
        public decimal Student_Exam_Score_60 { get; set; }
        public DateTime Exam_Report_Creation_Time { get; set; } 
        public DateTime Exam_Report_Last_Update_Time { get; set; }
        //Navigation Properties Below
        public ICollection<Class_Term_Subject_Report>? Class_Term_Subject_Reports { get; set; }
        public Exam? Exam {  get; set; }
        public Teacher_To_Stud_Class_And_Dept_Reg? Teacher_To_Stud_Class_And_Dept_Reg { get; set; }
        public ICollection<School_Exam_Report>? School_Exam_Report { get; set; }
    }
}
