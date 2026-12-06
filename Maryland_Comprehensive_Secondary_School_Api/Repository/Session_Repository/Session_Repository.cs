using Maryland_Comprehensive_Secondary_School_Api.Hi_De_Folder;
using Maryland_Comprehensive_Secondary_School_Api.MCSS_Database;
using Maryland_Comprehensive_Secondary_School_Api.Models;
using Maryland_Comprehensive_Secondary_School_Api.Repository.Mcss_Repository;
using Microsoft.EntityFrameworkCore;

namespace Maryland_Comprehensive_Secondary_School_Api.Repository.Session_Repository
{
    public class Session_Repository : Mcss_Repository<Session>, ISession_Repository
    {
        private readonly Mcss_Db _mcss_Db;
        private readonly IHi_De_Creator _hi_De_Creator;

        public Session_Repository(Mcss_Db mcss_Db, IHi_De_Creator hi_De_Creator) : base(mcss_Db)
        {
            _mcss_Db = mcss_Db;
            _hi_De_Creator = hi_De_Creator;
        }
        public async Task<Session> Get_Session_By_Id_Async(Guid id)
        {
            var session = await _mcss_Db.sessions.FirstOrDefaultAsync(session => session.Session_Id == _hi_De_Creator.Extractor(id));
            if (session == null)
            {
                throw new Exception();
            }
            return session;
        }

        public async Task<Session> Get_Session_By_Id_With_No_Tracking_Async(Guid id)
        {
            var session = await _mcss_Db.sessions.AsNoTracking().FirstOrDefaultAsync(session => session.Session_Id == _hi_De_Creator.Extractor(id));
            if (session == null)
            {
                throw new Exception();
            }
            return session;
        }
    }
}
