using Maryland_Comprehensive_Secondary_School_Api.Hi_De_Folder;
using Maryland_Comprehensive_Secondary_School_Api.MCSS_Database;
using Maryland_Comprehensive_Secondary_School_Api.Models;
using Maryland_Comprehensive_Secondary_School_Api.Repository.Mcss_Repository;
using Microsoft.EntityFrameworkCore;

namespace Maryland_Comprehensive_Secondary_School_Api.Repository.Subject_Repository
{
    public class Subject_Repository : Mcss_Repository<Subject>, ISubject_Repository
    {
        private readonly Mcss_Db _mcss_Db;
        private readonly IHi_De_Creator _hi_De_Creator;

        public Subject_Repository(Mcss_Db mcss_Db, IHi_De_Creator hi_De_Creator) : base(mcss_Db)
        {
            _mcss_Db = mcss_Db;
            _hi_De_Creator = hi_De_Creator;
        }
        public async Task<Subject> Get_Subject_By_Id_Async(Guid id)
        {
            var subject = await _mcss_Db.subjects.FirstOrDefaultAsync(subject => subject.Subject_Id == _hi_De_Creator.Extractor(id));
            if (subject == null)
            {
                throw new Exception();
            }
            return subject;
        }

        public async Task<Subject> Get_Subject_By_Id_With_No_Tracking_Async(Guid id)
        {
            var subject = await _mcss_Db.subjects.AsNoTracking().FirstOrDefaultAsync(subject => subject.Subject_Id == _hi_De_Creator.Extractor(id));
            if (subject == null)
            {
                throw new Exception();
            }
            return subject;
        }

    }
}
