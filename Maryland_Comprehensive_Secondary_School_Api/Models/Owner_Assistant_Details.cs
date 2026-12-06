using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Owner_Assistant_Details
    {
        public long Owner_Assistant_Id { get; set; }
        [Required]
        public Guid Owner_Assistant_Guid { get; set; }
        [Required]
        public Guid Owner_Assistant_Hi_De { get; set; }
        [Required]
        public string? Owner_Assistant_Email_Address { get; set; }
        [Required]
        public string? Owner_Assistant_Gender { get; set; }
        [Required]
        public decimal Owner_Assistant_Nin { get; set; }
        [Required]
        public string? Owner_Assistant_Tribe { get; set; }
        public DateTime Owner_Assistant_Last_Update_Time { get; set; }
        [Required]
        public string? Owner_Assistant_Name { get; set; }
        [Required]
        public decimal Owner_Assistant_Age { get; set; }
        [Required]
        public string? Owner_Assistant_Other_Occupation { get; set; }
        [Required]
        public string? Owner_Assistant_House_Address { get; set; }
        [Required]
        public decimal Owner_Assistant_Home_Number { get; set; }
        [Required]
        public decimal Owner_Assistant_Work_Number { get; set; }
        [Required]
        public DateTime Owner_Assistant_Registration_Date { get; set; }
        [Required]
        public string? Owner_Assistant_Nationality { get; set; }
        [Required]
        public string? Owner_Assistant_State_Of_Birth { get; set; }
        [Required]
        public string? Owner_Assistant_Country_Of_Birth { get; set; }
        [Required]
        public string? Owner_Assistant_Residential_State { get; set; }
        [Required]
        public DateTime Owner_Assistant_Creation_Date { get; set; }
        //Navigation Properties Below
        public ICollection<School>? School { get; set; }
    }
}
