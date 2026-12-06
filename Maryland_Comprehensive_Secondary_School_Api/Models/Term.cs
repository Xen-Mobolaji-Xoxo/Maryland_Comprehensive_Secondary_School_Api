using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Term
    {
        public long Term_Id { get; set; }
        [Required]
        public Guid Term_Guid { get; set; }
        [Required]
        public Guid Term_Hi_De {  get; set; }
        [Required]
        public string? Term_Name { get; set; }
        [Required]
        public DateTime Term_Creation_Time { get; set; }
        public DateTime Term_Last_Update_Time { get; set; }
        public ICollection<Class_Session_And_Term>? Class_Session_And_Terms { get; set; }
    }
}
