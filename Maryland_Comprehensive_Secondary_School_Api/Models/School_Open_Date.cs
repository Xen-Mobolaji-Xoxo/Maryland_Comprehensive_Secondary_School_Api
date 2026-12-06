using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class School_Open_Date
    {
        public long School_Open_Date_Id { get; set; }
        [Required]
        public Guid School_Open_Date_Guid { get; set; }
        [Required]
        public Guid School_Open_Date_Hi_De {  get; set; }
        [Required]
        public DateTime School_Open_Date_One { get; set; }
        [Required]
        public DateTime School_Open_Date_Two { get; set; }
        [Required]
        public DateTime School_Open_Date_Three { get; set; }
        [Required]
        public DateTime School_Open_Date_Four { get; set; }
        [Required]
        public DateTime School_Open_Date_Five { get; set; }
        [Required]
        public DateTime School_Open_Date_Six { get; set; }
        [Required]
        public DateTime School_Open_Date_Seven { get; set; }
        [Required]
        public DateTime School_Open_Date_Creation_Time { get; set; }
        public DateTime School_Open_Date_Last_Update_Time { get; set; }
        //Navigation Properties Below
        public ICollection<School>? School { get; set; }
        public ICollection<School_Branch>? School_Branch { get; set; }
    }
}
