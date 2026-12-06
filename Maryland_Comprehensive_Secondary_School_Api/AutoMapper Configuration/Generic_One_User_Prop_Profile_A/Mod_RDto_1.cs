using AutoMapper;
using Maryland_Comprehensive_Secondary_School_Api.Hi_De_Folder;
using Maryland_Comprehensive_Secondary_School_Api.Models.Model_Response_Dto;
using Maryland_Comprehensive_Secondary_School_Api.Models;
using Maryland_Comprehensive_Secondary_School_Api.AutoMapper_Configuration.Generic_One_User_Prop_Profile_A;
using System.Reflection;

namespace Maryland_Comprehensive_Secondary_School_Api.AutoMapper_Configuration.Generic_One_User_Prop_Profile_A
{
    public class Mod_RDto_1 : Profile
    {
        public Mod_RDto_1()
        {
            Type Destination_Object = typeof(Class_Details_Response_Dto);
            CreateMap<Class_Details, Class_Details_Response_Dto>()
            .AfterMap((src, dest) =>
            {
                var hi_De_Creator = new Hi_De_Creator();
                PropertyInfo[] properties = Destination_Object.GetProperties();
                PropertyInfo? Identity_Reference_Id = properties.FirstOrDefault(properties => properties.Name.Contains("Identity_Reference_Id") && properties.PropertyType == typeof(long));
                PropertyInfo? Hi_De = properties.FirstOrDefault(properties => properties.Name.Contains("Hi_De") && properties.PropertyType == typeof(Guid));
                if (Identity_Reference_Id == null || Hi_De == null)
                {
                    throw new Exception();
                }
                var hiDeValue = Hi_De.GetValue(dest);
                if (hiDeValue == null)
                {
                    throw new Exception();
                }
                Identity_Reference_Id.SetValue(dest, hi_De_Creator.Extractor((Guid)hiDeValue));
            });
        }
    }
}
