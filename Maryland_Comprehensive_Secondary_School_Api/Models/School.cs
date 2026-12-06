using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class School
    {
        public long School_Id { get; set; }
        [Required]
        public Guid School_Guid { get; set; }
        [Required]
        public Guid School_Hi_De{ get; set; }
        [Required]
        public string? School_Name { get; set;}
        [Required]
        public decimal School_Phone_Number_One { get; set; }
        [Required]
        public decimal School_Phone_Number_Two { get; set; }
        [Required]
        public string? School_Email_Address_One { get; set; }
        [Required]
        public string? School_Email_Address_Two { get; set; }
        [Required]
        public string? School_Type_One { get; set; }
        [Required]
        public string? School_Type_Two { get; set; }
        [Required]
        public int School_Branch_Count { get; set; }
        [Required]
        public DateTime School_Creation_Time { get; set; }
        public DateTime School_Last_Update_Time { get; set; }
        [Required]
        public Guid School_Owner_Hi_De { get; set; }
        [Required]
        public long School_Owner_Id { get; set; }
        [Required]
        public Guid School_Manager_Hi_De { get; set; }
        [Required]
        public long School_Manager_Id { get; set; }
        [Required]
        public Guid School_Owner_Assistant_Hi_De { get; set; }
        [Required]
        public long School_Owner_Assistant_Id { get; set; }
        [Required]
        public string? School_Motto { get; set; }
        [Required]
        public string? School_Vision { get; set; }
        [Required]
        public string? School_Description_One { get; set; }
        [Required]
        public string? School_Description_Two { get; set; }
        [Required]
        public string? School_Description_Three { get; set; }
        [Required]
        public Guid School_Open_Date_Hi_De { get; set; }
        [Required]
        public long School_Open_Date_Id { get; set; }
        //Navigation Properties Below
        public Owner_Details? Owner_Details { get; set; }
        public Manager_Details? Manager_Details { get; set; }
        public Owner_Assistant_Details? Owner_Assistant_Details { get; set; }
        public School_Open_Date? School_Open_Date { get; set; }
        public ICollection<School_Branch>? School_Branch { get; set; }
    }
}
