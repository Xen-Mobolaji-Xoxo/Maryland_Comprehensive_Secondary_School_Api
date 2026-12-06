using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Parent
    {
        public long Parent_Id{ get; set; }
        [Required]
        public Guid Parent_Guid { get; set; }
        [Required]
        public Guid Parent_Hi_De {  get; set; }
        [Required]
        public string? Parent_State_Of_Birth { get; set; }
        [Required]
        public string? Parent_Country_Of_Birth { get; set; }
        [Required]
        public decimal Parent_Home_Number { get; set; }
        [Required]
        public decimal Parent_Work_Number { get; set; }
        [Required]
        public string? Parent_Occupation {  get; set; }
        [Required]
        public string? Parent_Address { get; set; }
        [Required]
        public string? Parent_Email_Address { get; set; }
        [Required]
        public DateTime Parent_Creation_Date { get; set; }
        [Required]
        public string? Parent_Nationality { get; set; }
        [Required]
        public Guid Parent_School_Branch_Hi_De{ get; set; }
        [Required]
        public long Parent_School_Branch_Id { get; set; }
        [Required]
        public decimal Parent_Nin { get; set; }
        [Required]
        public string? Parent_First_Name { get; set; }
        [Required]
        public string? Parent_Middle_Name { get; set; }
        [Required]
        public string? Parent_Last_Name { get; set; }
        [Required]
        public string? Parent_Tribe_Or_Clan { get; set; }
        [Required]
        public string? Parent_Residential_State { get; set; }
        public DateTime Parent_Last_Update_Time { get; set; }
        [Required]
        public string? Parent_Gender { get; set; }
        //Navigation Properties Below
        public ICollection<Student_To_Parent_Registration>? Student_To_Parent_Registration { get; set; }
        public School_Branch? School_Branch { get; set; }
        public ICollection<Registered_Parent_Students>? Registered_Parent_Students { get; set; }
        public ICollection<Registered_Student_Parents>? Registered_Student_Parents { get; set; }
    }
}
