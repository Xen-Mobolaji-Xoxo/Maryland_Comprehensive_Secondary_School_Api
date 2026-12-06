using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class School_Branch
    {
        public long School_Branch_Id { get; set; }
        [Required]
        public Guid School_Branch_Guid { get; set; }
        [Required]
        public Guid School_Branch_Hi_De { get; set; }
        [Required]
        public string? School_Branch_Address { get; set; }
        [Required]
        public string? School_Branch_Type { get; set; }
        [Required]
        public string? School_Branch_Email_One { get; set; }
        [Required]
        public string? School_Branch_Email_Two { get; set; }
        [Required]
        public string? School_Branch_Name { get; set; }
        [Required]
        public Guid School_Branch_Open_Date_Hi_De { get; set; }
        [Required]
        public long School_Branch_Open_Date_Id { get; set; }
        [Required]
        public DateTime School_Branch_Creation_Date { get; set; }
        public DateTime School_Branch_Last_Update_Time { get; set; }
        [Required]
        public Guid School_Hi_De { get; set; }
        [Required]
        public long School_Id { get; set; }
        //Navigation Properties Below
        public ICollection<Parent>? Parent {  get; set; }
        public School_Open_Date? School_Open_Date { get; set; }
        public School? School { get; set; }
        public ICollection<Staff>? Staff { get; set; }
        public ICollection<Staff_To_Principal_Id_Generation>? Staff_To_Principal_Id_Generation { get; set; }
        public ICollection<Staff_To_Vice_Principal_Id_Generation>? Staff_To_Vice_Principal_Id_Generation { get; set; }
        public ICollection<Student>? Student { get; set;}
    }
}
