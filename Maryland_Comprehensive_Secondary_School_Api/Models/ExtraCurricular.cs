using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class ExtraCurricular
    {
        public long ECC_Id { get; set; }
        [Required]
        public Guid ECC_Guid { get; set; }
        [Required]
        public Guid ECC_Hi_De {  get; set; }
        [Required]
        public string? ECC_Name { get; set;}
        [Required]
        public string? ECC_Description { get; set;}
        [Required]
        public DateTime ECC_Creation_Date { get; set; }
        public DateTime ECC_Last_Update_Time { get; set; }
        //Navigation Properties Below
        public ICollection<ExtraCurricular_Leadership_Assignment>? ExtraCurricular_Leadership_Assignment { get; set; }
    }
}
