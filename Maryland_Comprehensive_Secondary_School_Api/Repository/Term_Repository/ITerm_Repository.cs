using Maryland_Comprehensive_Secondary_School_Api.Models;
using Maryland_Comprehensive_Secondary_School_Api.Repository.Mcss_Repository;

namespace Maryland_Comprehensive_Secondary_School_Api.Repository.Term_Repository
{
    public interface ITerm_Repository : IMcss_Repository<Term>
    {
        Task<Term> Get_Term_By_Id_Async(Guid id);
        Task<Term> Get_Term_By_Id_With_No_Tracking_Async(Guid id);
    }
}
