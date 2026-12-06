using Maryland_Comprehensive_Secondary_School_Api.Models;
using Maryland_Comprehensive_Secondary_School_Api.Repository.Mcss_Repository;

namespace Maryland_Comprehensive_Secondary_School_Api.Repository.Class_Details_Repository
{
    public interface IClass_Details_Repository : IMcss_Repository<Class_Details>
    {
        Task<Class_Details> Get_Class_Details_By_Id_WithNoTracking_Async(Guid id);
        Task<Class_Details> Get_Class_Details_By_Id_Async(Guid id);
    }
}
