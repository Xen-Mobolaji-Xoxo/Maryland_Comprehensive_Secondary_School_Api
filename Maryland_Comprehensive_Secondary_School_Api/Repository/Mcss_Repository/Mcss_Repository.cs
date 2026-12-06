using Maryland_Comprehensive_Secondary_School_Api.Hi_De_Folder;
using Maryland_Comprehensive_Secondary_School_Api.MCSS_Database;
using Maryland_Comprehensive_Secondary_School_Api.Models;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Maryland_Comprehensive_Secondary_School_Api.Repository.Mcss_Repository
{
    public class Mcss_Repository<T> : IMcss_Repository<T> where T : class
    {
        private readonly Mcss_Db _mcss_Db;
        internal DbSet<T> _dbSet;
        public Mcss_Repository(Mcss_Db mcss_Db)
        {
            _mcss_Db = mcss_Db;
            _dbSet = _mcss_Db.Set<T>();
        }
        public IEnumerable<T> Get_All_Records(Expression<Func<T, bool>>? Filter = null)
        {
            if(Filter != null)
            {
                return _dbSet.Where(Filter);
            }
            return _dbSet;
        }

        public async Task<T> Get_Record_Async(Expression<Func<T, bool>> Filter, bool? With_Tracking = true)
        {
            if(With_Tracking == false)
            {
                var Filtered_With_No_Tracking = await _dbSet.AsNoTracking().FirstOrDefaultAsync(Filter);
                if (Filtered_With_No_Tracking == null)
                {
                    throw new Exception();
                }
                return Filtered_With_No_Tracking;
            }
            else
            {
                var Filtered_With_Tracking = await _dbSet.FirstOrDefaultAsync(Filter);
                if (Filtered_With_Tracking == null)
                {
                    throw new Exception();
                }
                return Filtered_With_Tracking;
            }
        }

        public async Task Post_And_Save_Record_Async(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _mcss_Db.SaveChangesAsync();
        }

        public async Task Remove_And_Save_Record_Async(T entity)
        {
            _dbSet.Remove(entity);
            await _mcss_Db.SaveChangesAsync();
        }

        public async Task SaveChanges_Async()
        {
            await _mcss_Db.SaveChangesAsync();
        }

        public async Task Update_And_Save_Recoord_Async(T entity)
        {
            _dbSet.Update(entity);
            await _mcss_Db.SaveChangesAsync();
        }
    }
}
