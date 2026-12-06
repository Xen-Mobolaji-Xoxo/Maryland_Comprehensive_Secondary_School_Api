using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Student_Id_To_Ecc_Team_Captain_Assistant_Id_Generation
    {
        public long ECC_Team_Captain_Assistant_Id { get; set; }
        [Required]
        public Guid ECC_Team_Captain_Assistant_Guid { get; set; }
        [Required]
        public Guid ECC_Team_Captain_Assistant_Hi_De { get; set; }
        [Required]
        public Guid Student_Hi_De { get; set; }
        [Required]
        public long Student_Id { get; set; }
        [Required]
        public DateTime ECC_Team_Captain_Assistant_Creation_Time { get; set; }
        public DateTime ECC_Team_Captain_Assistant_Last_Update_Time { get; set; }
        [Required]
        public string? ECC_Role_Name { get; set; }
        //Navigation Properties Below
        public ICollection<ExtraCurricular_Leadership_Assignment>? ExtraCurricular_Leadership_Assignment { get; set; }
        public Student? Student { get; set; }

    }
}
