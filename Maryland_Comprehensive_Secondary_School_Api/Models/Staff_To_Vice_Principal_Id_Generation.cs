using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Staff_To_Vice_Principal_Id_Generation
    {
        [Key]
        public long Vice_Principal_Id { get; set; }
        [Required]
        public Guid Vice_Principal_Guid { get; set; }
        [Required]
        public Guid Vice_Principal_Hi_De { get; set; }
        [Required]
        public long Staff_Id { get; set; }
        [Required]
        public Guid Staff_Hi_De { get; set; }
        [Required]
        public DateTime Vice_Principal_Creation_Time { get; set; }
        public DateTime Vice_Principal_Last_Update_Time { get; set; }
        [Required]
        public string? Vice_Principal_Motivation { get; set; }
        [Required]
        public string? Vice_Principal_Note_To_The_World { get; set; }
        [Required]
        public long School_Branch_Id { get; set; }
        [Required]
        public Guid School_Branch_Hi_De { get; set; }
        //Navigation Properties Below
        public Staff? Staff { get; set; }
        public School_Branch? School_Branch { get; set; }
    }
}
