using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Student_Id_To_Ecc_Leader_Id_Generation
    {
        public long ECC_Leader_Id { get; set; }
        [Required]
        public Guid ECC_Leader_Guid { get; set; }
        [Required]
        public Guid ECC_Leader_Hi_De { get; set; }
        [Required]
        public Guid Student_Hi_De { get; set; }
        [Required]
        public long Student_Id { get; set; }
        [Required]
        public DateTime ECC_Leader_Creation_Time { get; set; }
        public DateTime ECC_Leader_Last_Update_Time { get; set; }
        [Required]
        public string? ECC_Role_Name { get; set; }
        //Navigation Properties Below
        public ICollection<ECC_Leader_To_Student_ExtraCurricular_Activity_Registration>? ECC_Leader_To_Student_ExtraCurricular_Activity_Registration { get; set; }
        public ICollection<ExtraCurricular_Leadership_Assignment>? ExtraCurricular_Leadership_Assignment { get; set; }
        public Student? Student { get; set; }
    }
}
