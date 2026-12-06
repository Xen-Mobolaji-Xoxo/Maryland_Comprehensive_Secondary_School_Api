using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Staff_To_Principal_Id_Generation
    {
        [Key]
        public long Principal_Id { get; set; }
        [Required]
        public Guid Principal_Guid { get; set; }
        [Required]
        public Guid Principal_Hi_De {  get; set; }
        [Required]
        public long Staff_Id { get; set; }
        [Required]
        public Guid Staff_Hi_De { get; set;}
        [Required]
        public DateTime Principal_Creation_Time { get; set; }
        public DateTime Principal_Last_Update_Time { get; set; }
        [Required]
        public string? Principal_Motivation {  get; set; }
        [Required]
        public string? Principal_Note_To_The_World { get; set; }
        [Required]
        public long School_Branch_Id { get; set; }
        [Required]
        public Guid School_Branch_Hi_De { get; set; }
        public Staff? Staff { get; set; }
        public School_Branch? School_Branch { get; set; }
    }
}
