using AutoMapper;
using Maryland_Comprehensive_Secondary_School_Api.Models.Model_Dto;
using Maryland_Comprehensive_Secondary_School_Api.Models;
using System.Reflection;

namespace Maryland_Comprehensive_Secondary_School_Api.AutoMapper_Configuration.Subject_Profile
{
    public class MDto_Mod_5 : Profile
    {
        public MDto_Mod_5()
        {
            Type Destination_Object = typeof(Subject);
            CreateMap<Subject_Dto, Subject>().
            AfterMap((src, dest) =>
            {
                PropertyInfo[] properties = Destination_Object.GetProperties();
                PropertyInfo? property = properties.FirstOrDefault(properties => properties.Name.Contains("_Id") && properties.PropertyType == typeof(long));
                if (property == null)
                {
                    throw new Exception();
                }
                property.SetValue(dest, 0);
            }).
            AfterMap((src, dest) =>
            {
                PropertyInfo[] properties = Destination_Object.GetProperties();
                PropertyInfo? property = properties.FirstOrDefault(properties => properties.Name.Contains("Guid") && properties.PropertyType == typeof(Guid));
                if (property == null)
                {
                    throw new Exception();
                }
                property.SetValue(dest, Guid.NewGuid());
            }).
            AfterMap((src, dest) =>
            {
                PropertyInfo[] properties = Destination_Object.GetProperties();
                PropertyInfo? property = properties.FirstOrDefault(properties => properties.Name.Contains("Hi_De") && properties.PropertyType == typeof(Guid));
                if (property == null)
                {
                    throw new Exception();
                }
                property.SetValue(dest, Guid.Empty);
            }).
            AfterMap((src, dest) =>
            {
                PropertyInfo[] properties = Destination_Object.GetProperties();
                PropertyInfo? property = properties.FirstOrDefault(properties => properties.Name.Contains("Creation_Time") && properties.PropertyType == typeof(DateTime));
                if (property == null)
                {
                    throw new Exception();
                }
                property.SetValue(dest, DateTime.Now);
            }).
            AfterMap((src, dest) =>
            {
                PropertyInfo[] properties = Destination_Object.GetProperties();
                PropertyInfo? property = properties.FirstOrDefault(properties => properties.Name.Contains("Last_Update_Time") && properties.PropertyType == typeof(DateTime));
                if (property == null)
                {
                    throw new Exception();
                }
                property.SetValue(dest, DateTime.MinValue);
            });
        }
    }
}
