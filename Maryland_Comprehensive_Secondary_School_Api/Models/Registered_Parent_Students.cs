using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Registered_Parent_Students
    {
        [Key]
        public long RPS_Id { get; set; }
        [Required]
        public Guid RPS_Guid { get; set; }
        [Required]
        public Guid RPS_Hi_De { get; set; }
        [Required]
        public long Parent_Id { get; set; }
        [Required]
        public Guid Parent_Hi_De { get; set; }
        [Required]
        public long STPR_One_Id { get; set; }
        [Required]
        public Guid STPR_One_Hi_De { get; set; }
        [Required]
        public long Student_One_Id { get; set; }
        [Required]
        public Guid Student_One_Hi_De { get; set; }
        [Required]
        public long STPR_Two_Id { get; set; }
        [Required]
        public Guid STPR_Two_Hi_De { get; set; }
        [Required]
        public long Student_Two_Id { get; set; }
        [Required]
        public Guid Student_Two_Hi_De { get; set; }
        [Required]
        public long STPR_Three_Id { get; set; }
        [Required]
        public Guid STPR_Three_Hi_De { get; set; }
        [Required]
        public long Student_Three_Id { get; set; }
        [Required]
        public Guid Student_Three_Hi_De { get; set; }
        [Required]
        public long STPR_Four_Id { get; set; }
        [Required]
        public Guid STPR_Four_Hi_De { get; set; }
        [Required]
        public long Student_Four_Id { get; set; }
        [Required]
        public Guid Student_Four_Hi_De { get; set; }
        [Required]
        public long STPR_Five_Id { get; set; }
        [Required]
        public Guid STPR_Five_Hi_De { get; set; }
        [Required]
        public long Student_Five_Id { get; set; }
        [Required]
        public Guid Student_Five_Hi_De { get; set; }
        [Required]
        public DateTime RPS_Creation_Time { get; set; }
        public DateTime RPS_Last_Update_Time { get; set; }
        //Navigation Properties Below
        public Parent? Parent { get; set; }
        public Student_To_Parent_Registration? Student_To_Parent_Registration { get; set; }
        public Student? Student { get; set; }

    }
}
