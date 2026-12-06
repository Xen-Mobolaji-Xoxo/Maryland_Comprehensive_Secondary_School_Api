using AutoMapper;
using Maryland_Comprehensive_Secondary_School_Api.Models.Model_Dto;
using Maryland_Comprehensive_Secondary_School_Api.Models;
using System.Reflection;

namespace Maryland_Comprehensive_Secondary_School_Api.AutoMapper_Configuration.Session_Profile
{
    public class Mod_Mod_5 : Profile
    {
        public Mod_Mod_5()
        {
            Type Destination_Object = typeof(Session);
            PropertyInfo[] properties = Destination_Object.GetProperties();
            PropertyInfo? Id = properties.FirstOrDefault(properties => properties.Name.Contains("_Id") && properties.PropertyType == typeof(long));
            PropertyInfo? Guid = properties.FirstOrDefault(properties => properties.Name.Contains("_Guid") && properties.PropertyType == typeof(Guid));
            PropertyInfo? Hi_De = properties.FirstOrDefault(properties => properties.Name.Contains("_Hi_De") && properties.PropertyType == typeof(Guid));
            PropertyInfo? Creation_Time = properties.FirstOrDefault(properties => properties.Name.Contains("Creation_Time") && properties.PropertyType == typeof(DateTime));
            if (Creation_Time == null || Id == null || Guid == null || Hi_De == null)
            {
                throw new Exception();
            }

            CreateMap<Session, Session>()
            .ForMember(Id.Name, opt => opt.Ignore())
            .ForMember(Guid.Name, opt => opt.Ignore())
            .ForMember(Hi_De.Name, opt => opt.Ignore())
            .ForMember(Creation_Time.Name, opt => opt.Ignore()).
            AfterMap((src, dest) =>
            {
                PropertyInfo[] properties = Destination_Object.GetProperties();
                PropertyInfo? property = properties.FirstOrDefault(properties => properties.Name.Contains("Last_Update") && properties.PropertyType == typeof(DateTime));
                if (property == null)
                {
                    throw new Exception();
                }
                property.SetValue(dest, DateTime.Now);
            });
        }
    }
}
