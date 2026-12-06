using AutoMapper;
using Maryland_Comprehensive_Secondary_School_Api.Models;
using Maryland_Comprehensive_Secondary_School_Api.Models.Model_Dto;

namespace Maryland_Comprehensive_Secondary_School_Api.AutoMapper_Configuration.Subject_Profile
{
    public class MDto_Mod_0 : Profile
    {
        public MDto_Mod_0()
        {
            CreateMap<Subject_Dto, Subject>();
        }
    }
}
