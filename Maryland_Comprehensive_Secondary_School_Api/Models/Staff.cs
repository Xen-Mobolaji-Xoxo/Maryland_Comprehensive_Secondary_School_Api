using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Staff
    {
        public long Staff_Id { get; set; }
        [Required]
        public Guid Staff_Guid { get; set; }
        [Required]
        public Guid Staff_Hi_De {  get; set; }
        [Required]
        public Guid Staff_Category_Hi_De { get; set; }
        [Required]
        public long Staff_Category_Id { get; set; }
        [Required]
        public string? Staff_First_Name { get; set; }
        [Required]
        public string? Staff_Middle_Name { get; set; }
        [Required]
        public string? Staff_Last_Name { get; set; }
        [Required]
        public decimal Staff_Age { get; set; }
        [Required]
        public decimal Staff_Nin {  get; set; }
        [Required]
        public string? Staff_Previous_Job { get; set; }
        [Required]
        public string? Staff_Reason_For_Leaving_Previous_Job { get; set; }
        [Required]
        public string? Staff_Gender { get; set; }
        [Required]
        public string? Staff_Address { get; set; }
        [Required]
        public decimal Staff_Home_Number { get; set; }
        [Required]
        public decimal Staff_Work_Number { get; set; }
        [Required]
        public string? Staff_Email_Address { get; set; }
        [Required]
        public decimal Staff_Pay_Raise {  get; set; }
        [Required]
        public decimal Staff_Pay_Cut { get; set; }
        [Required]
        public decimal Staff_Pay {  get; set; }
        [Required]
        public bool Staff_Category_Pay_Option {  get; set; }
        [Required]
        public Guid School_Branch_Hi_De { get; set; }
        [Required]
        public long School_Branch_Id { get; set; }
        [Required]
        public bool IsStaffTeacher { get; set; }
        [Required]
        public string? Staff_Nationality { get; set; }
        [Required]
        public string? Staff_Residential_State { get; set; }
        [Required]
        public string? Staff_Country_Of_Birth { get; set; }
        [Required]
        public string? Staff_State_Of_Origin { get; set; }
        [Required]
        public string? Staff_Tribe_Or_Clan { get; set; }
        [Required]
        public DateTime Staff_Creation_Time { get; set; }
        public DateTime Staff_Last_Update_Time { get; set; }
        //Navigation Properties Below
        public Staff_Category? Staff_Category { get; set; }
        public School_Branch? School_Branch { get; set; }
        public ICollection<Staff_Id_To_Ecc_Co_Leader_Id_Generation>? Staff_Id_To_Ecc_Co_Leader_Id_Generation { get; set; }
        public ICollection<Staff_Id_To_Ecc_Leader_Id_Generation>? Staff_Id_To_Ecc_Leader_Id_Generation { get; set; }
        public ICollection<Staff_To_Principal_Id_Generation>? Staff_To_Principal_Id_Generation { get; set; }
        public ICollection<Staff_To_Teacher_Id_Generation>? Staff_To_Teacher_Id_Generation { get; set; }
        public ICollection<Staff_To_Vice_Principal_Id_Generation>? Staff_To_Vice_Principal_Id_Generation { get; set; }
    }
}
