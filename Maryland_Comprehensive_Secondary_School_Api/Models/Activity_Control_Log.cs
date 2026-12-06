using System.ComponentModel.DataAnnotations;

namespace Maryland_Comprehensive_Secondary_School_Api.Models
{
    public class Activity_Control_Log
    {
        [Required]
        public long Activity_Control_Log_Id { get; set; }
        [Required]
        public Guid Activity_Control_Log_Guid { get; set; }
        [Required]
        public Guid Activity_Control_Log_Hi_De {  get; set; }
        [Required]
        public Guid Activity_Control_Trigger_Hi_De { get; set; }
        [Required]
        public long Activity_Control_Trigger_Id { get; set; }
        [Required]
        public DateTime Activity_Control_Log_Creation_Time { get; set; }
        public DateTime Activity_Control_Log_Last_Update_Time { get; set; }
        //Navigation Properties Below
        public Activity_Control_Trigger? Activity_Control_Trigger { get; set; }
    }
}
