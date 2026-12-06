using AutoMapper;
using Maryland_Comprehensive_Secondary_School_Api.Models.Model_Dto;
using Maryland_Comprehensive_Secondary_School_Api.Models;

namespace Maryland_Comprehensive_Secondary_School_Api.AutoMapper_Configuration.Class_Details_Profile
{
    public class MDto_Mod_0 : Profile
    {
        public MDto_Mod_0()
        {
            CreateMap<Class_Details_Dto, Class_Details>();
        }
    }
}
