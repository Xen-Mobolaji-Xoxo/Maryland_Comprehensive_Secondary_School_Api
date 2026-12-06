using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Manager_Details
    {
        public long Manager_Id { get; set; }
        [Required]
        public Guid Manager_Guid { get; set; }
        [Required]
        public Guid Manager_Hi_De { get; set; }
        [Required]
        public string? Manager_Name { get; set; }
        [Required]
        public decimal Manager_Age { get; set; }
        [Required]
        public string? Manager_Other_Occupation { get; set; }
        [Required]
        public string? Manager_Motivation { get; set; }
        [Required]
        public string? Manager_Note_To_The_World { get; set; }
        [Required]          
        public decimal Manager_Home_Number { get; set; }
        [Required]
        public decimal Manager_Work_Number { get; set; }
        [Required]
        public string? Manager_Gender { get; set; }
        [Required]
        public string? Manager_Nationality { get; set; }
        [Required]
        public string? Manager_Tribe { get; set; }
        [Required]
        public string? Manager_Email { get; set; }
        [Required]
        public decimal Manager_Nin { get; set; }
        public DateTime Manager_Last_Update_Time { get; set; }
        [Required]
        public string? Manager_State_Of_Birth { get; set; }
        [Required]
        public string? Manager_Country_Of_Birth { get; set; }
        [Required]
        public string? Manager_Residential_State { get; set; }
        [Required]
        public string? Manager_Address { get; set; }
        [Required]                                                                                                                                                  
        public DateTime Manager_Creation_Time { get; set; }
        //Navigation Properties Below
        public ICollection<School>? School { get; set; }
    }
}
