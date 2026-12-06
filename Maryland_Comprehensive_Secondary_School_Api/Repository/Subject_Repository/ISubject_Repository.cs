using Maryland_Comprehensive_Secondary_School_Api.Models;
using Maryland_Comprehensive_Secondary_School_Api.Repository.Mcss_Repository;

namespace Maryland_Comprehensive_Secondary_School_Api.Repository.Subject_Repository
{
    public interface ISubject_Repository : IMcss_Repository<Subject>
    {
        Task<Subject> Get_Subject_By_Id_Async(Guid id);
        Task<Subject> Get_Subject_By_Id_With_No_Tracking_Async(Guid id);
    }
}
