using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Staff_Category
    {
        public long Staff_Category_Id { get; set; }
        [Required]
        public Guid Staff_Category_Guid { get; set; }
        [Required]
        public Guid Staff_Category_Hi_De {  get; set; }
        [Required]
        public string? Staff_Category_Name { get; set; }
        [Required]
        public decimal Staff_Category_Pay { get; set; }
        [Required]
        public decimal All_Staff_Category_Raise { get; set; }
        [Required]
        public decimal All_Staff_Category_Cut { get; set; }
        [Required]
        public DateTime Staff_Category_Creation_Time { get; set; }
        public DateTime Staff_Category_Last_Update_Time { get; set; }
        //Navigation Properties Below
        public ICollection<Staff>? Staff { get; set; }
    }
}
