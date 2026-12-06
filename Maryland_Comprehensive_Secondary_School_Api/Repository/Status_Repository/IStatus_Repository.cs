using Maryland_Comprehensive_Secondary_School_Api.Models;
using Maryland_Comprehensive_Secondary_School_Api.Repository.Mcss_Repository;

namespace Maryland_Comprehensive_Secondary_School_Api.Repository.Status_Repository
{
    public interface IStatus_Repository : IMcss_Repository<Status>
    {
        Task<Status> Get_Status_By_Id_Async(Guid id);
        Task<Status> Get_Status_By_Id_With_No_Tracking_Async(Guid id);
    }
}
