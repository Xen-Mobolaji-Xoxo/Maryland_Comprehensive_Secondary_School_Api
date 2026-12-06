using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Activity_Control_Trigger
    {
        public long Activity_Control_Trigger_Id { get; set; }
        [Required]
        public Guid Activity_Control_Trigger_Guid { get; set; }
        [Required]
        public Guid Activity_Control_Trigger_Hi_De {  get; set; }
        [Required]
        public string? Activity_Control_Trigger_Name { get; set; }
        [Required]
        public string? Activity_Control_Trigger_Description { get; set; }
        [Required]
        public DateTime Activity_Control_Trigger_Creation_Time { get; set; }
        public DateTime Activity_Control_Trigger_Last_Update_Time { get; set; }
        //Navigation Properties Below
        public ICollection<Activity_Control_Log>? Activity_Control_Log { get; set; }
    }
}
