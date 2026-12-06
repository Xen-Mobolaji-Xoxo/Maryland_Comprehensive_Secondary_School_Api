using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Department_Subject_Teacher
    {
        public long Dept_Subj_Id { get; set; }
        [Required]
        public Guid Dept_Subj_Guid { get; set; }
        [Required]
        public Guid Dept_Subj_Hi_De {  get; set; }
        [Required]
        public Guid Department_Hi_De { get; set; }
        [Required]
        public long Department_Id { get; set; }
        [Required]
        public Guid Subject_Hi_De { get; set; }
        [Required]
        public long Subject_Id { get; set;}
        [Required]
        public Guid Teacher_Hi_De { get; set; }
        [Required]
        public long Teacher_Id { get;set; }
        [Required]
        public DateTime Dept_Subj_Creation_Time { get; set; }
        public DateTime Dept_Subj_Last_Update_Time { get; set; }
        public Subject? Subjects { get; set; }
        public Department? Departments { get; set; }
        public Staff_To_Teacher_Id_Generation? Staff_To_Teacher_Id_Generation { get; set; }
        public ICollection<Teacher_To_Stud_Class_And_Dept_Reg>? Teacher_To_Stud_Class_And_Dept_Reg { get; set; }
    }
}
