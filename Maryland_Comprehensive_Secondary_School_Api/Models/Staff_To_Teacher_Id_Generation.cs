using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Staff_To_Teacher_Id_Generation
    {
        public long Teacher_Id { get; set; }
        [Required]
        public Guid Teacher_Guid { get; set; }
        [Required]
        public Guid Teacher_Hi_De { get; set; }
        [Required]
        public Guid Staff_Hi_De { get; set; }
        [Required]
        public long Staff_Id { get; set; }
        [Required]
        public DateTime Teacher_Creation_Time { get; set; }
        public DateTime Teacher_Last_Update_Time { get; set; }
        //Navigation Properties Below
        public ICollection<Department_Subject_Teacher>? Department_Subject_Teachers { get; set; }
        public ICollection<Teacher_To_Stud_Class_And_Dept_Reg>? Teacher_To_Stud_Class_And_Dept_Reg { get; set; }
        public Staff? Staff { get; set; }

    }
}
