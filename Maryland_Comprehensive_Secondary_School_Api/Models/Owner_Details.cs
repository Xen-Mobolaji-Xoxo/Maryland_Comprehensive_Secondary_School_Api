using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Owner_Details
    {
        public long Owner_Id { get; set; }
        [Required]
        public Guid Owner_Guid { get; set; }
        [Required]
        public Guid Owner_Hi_De { get; set; }
        [Required]
        public string? Owner_Email_Address { get; set; }
        [Required]
        public decimal Owner_Nin { get; set; }
        [Required]
        public string? Owner_Tribe {  get; set; }
        public DateTime Owner_Last_Update_Time { get; set; }
        [Required]
        public string? Owner_Name { get; set; }
        [Required]
        public decimal Owner_Age { get; set; }
        [Required]
        public string? Owner_Other_Occupations { get; set; }
        [Required]
        public string? Owner_Motivation { get; set; }
        [Required]
        public string? Owner_Note_To_The_World { get; set; }
        [Required]
        public decimal Owner_Home_Number { get; set; }
        [Required]
        public decimal Owner_Work_Number { get; set; }
        [Required]
        public string? Owner_Gender { get; set; }
        [Required]
        public DateTime Owner_Creation_Date { get; set; }
        [Required]
        public string? Owner_Nationality { get; set; }
        [Required]
        public string? Owner_State_Of_Birth { get; set; }
        [Required]
        public string? Owner_Country_Of_Birth { get; set; }
        [Required]
        public string? Owner_Residential_State { get; set; }
        //Navigation Properties Below
        public ICollection<School>? School {  get; set; }
    }
}
