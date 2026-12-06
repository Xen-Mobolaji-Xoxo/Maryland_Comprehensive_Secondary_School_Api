using Maryland_Comprehensive_Secondary_School_Api.Models;
using System.Linq.Expressions;

namespace Maryland_Comprehensive_Secondary_School_Api.Repository.Mcss_Repository
{
    public interface IMcss_Repository<T> where T : class
    {
        IEnumerable<T> Get_All_Records(Expression<Func<T,bool>>? Filter = null);
        Task<T> Get_Record_Async (Expression<Func<T,bool>> Filter, bool? With_Tracking = true);
        Task Post_And_Save_Record_Async(T entity);
        Task Remove_And_Save_Record_Async(T entity);
        Task SaveChanges_Async();
        Task Update_And_Save_Recoord_Async(T entity);
    }
}
