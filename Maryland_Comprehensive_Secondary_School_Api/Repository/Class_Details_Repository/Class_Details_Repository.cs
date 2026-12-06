using Maryland_Comprehensive_Secondary_School_Api.Hi_De_Folder;
using Maryland_Comprehensive_Secondary_School_Api.MCSS_Database;
using Maryland_Comprehensive_Secondary_School_Api.Models;
using Maryland_Comprehensive_Secondary_School_Api.Repository.Mcss_Repository;
using Microsoft.EntityFrameworkCore;

namespace Maryland_Comprehensive_Secondary_School_Api.Repository.Class_Details_Repository
{
    public class Class_Details_Repository : Mcss_Repository<Class_Details>, IClass_Details_Repository
    {
        private readonly Mcss_Db _mcss_Db;
        private readonly IHi_De_Creator _hi_De_Creator;

        public Class_Details_Repository(Mcss_Db mcss_Db, IHi_De_Creator hi_De_Creator) :base(mcss_Db)
        {
            _mcss_Db = mcss_Db;
            _hi_De_Creator = hi_De_Creator;
        }

        public async Task<Class_Details> Get_Class_Details_By_Id_Async(Guid id)
        {
            var class_Detail = await _mcss_Db.class_Details.FirstOrDefaultAsync(CD => CD.Class_Id == _hi_De_Creator.Extractor(id));
            if (class_Detail == null)
            {
                throw new Exception();
            }
            return class_Detail;
        }

        public async Task<Class_Details> Get_Class_Details_By_Id_WithNoTracking_Async(Guid id)
        {
            var class_Detail = await _mcss_Db.class_Details.AsNoTracking().FirstOrDefaultAsync(CD => CD.Class_Id == _hi_De_Creator.Extractor(id));
            if (class_Detail == null)
            {
                throw new Exception();
            }
            return class_Detail;
        }
    }
}
