using Maryland_Comprehensive_Secondary_School_Api.Models;
using Maryland_Comprehensive_Secondary_School_Api.Repository.Mcss_Repository;

namespace Maryland_Comprehensive_Secondary_School_Api.Repository.Session_Repository
{
    public interface ISession_Repository : IMcss_Repository<Session>
    {
        Task<Session> Get_Session_By_Id_Async(Guid id);
        Task<Session> Get_Session_By_Id_With_No_Tracking_Async(Guid id);

    }
}
