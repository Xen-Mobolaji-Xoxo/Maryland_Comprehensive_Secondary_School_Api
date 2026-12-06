using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Student
    {
        public long Student_Id { get; set; }
        [Required]
        public Guid Student_Guid { get; set; }
        [Required]
        public Guid Student_Hi_De { get; set; }
        [Required]
        public string? Student_First_Name { get; set; }
        [Required]
        public string? Student_Middle_Name{ get; set; }
        [Required]
        public string? Student_Last_Name{ get; set; }
        [Required]
        public string? Student_Current_Class_To_Join { get; set; }
        [Required]
        public Guid School_Branch_Hi_De { get; set; }
        [Required]
        public long School_Branch_Id { get; set; }
        [Required]
        public string? Student_Home_Address { get; set; }
        [Required]
        public string? Student_Email_Address { get; set; }
        [Required]
        public string? Student_Gender { get; set; }
        [Required]
        public string? Student_Tribe_Or_Clan { get; set; }
        [Required]
        public DateTime Student_Date_Of_Birth { get; set; }
        [Required]
        public DateTime Student_Creation_Date { get; set; }
        [Required]
        public decimal Student_Phone_Number { get; set; }
        [Required]
        public string? Student_State_Of_Birth { get; set; }
        [Required]  
        public string? Student_Country_Of_Birth { get; set; }
        public DateTime Student_Last_Update_Time { get; set; }
        //Navigation Properties Below
        public ICollection<Student_To_Parent_Registration>? Student_To_Parent_Registration { get; set; }
        public ICollection<ECC_Leader_To_Student_ExtraCurricular_Activity_Registration>? ECC_Leader_To_Student_ExtraCurricular_Activity_Registration { get; set; }
        public ICollection<Teacher_To_Stud_Class_And_Dept_Reg>? Teacher_To_Stud_Class_And_Dept_Reg { get; set; }
        public ICollection<Registered_Parent_Students>? Registered_Parent_Students { get; set; }
        public ICollection<Registered_Student_Parents>? Registered_Student_Parents { get; set; }
        public School_Branch? School_Branch { get; set; }
        public ICollection<Student_Id_To_Ecc_Co_Leader_Id_Generation>? Student_Id_To_Ecc_Co_Leader_Id_Generation { get; set; }
        public ICollection<Student_Id_To_Ecc_Leader_Id_Generation>? Student_Id_To_Ecc_Leader_Id_Generation { get; set; }
        public ICollection<Student_Id_To_Ecc_Team_Captain_Assistant_Id_Generation>? Student_Id_To_Ecc_Team_Captain_Assistant_Id_Generation { get; set; }
        public ICollection<Student_Id_To_Ecc_Team_Captain_Id_Generation>? Student_Id_To_Ecc_Team_Captain_Id_Generation { get; set; }

    }
}
