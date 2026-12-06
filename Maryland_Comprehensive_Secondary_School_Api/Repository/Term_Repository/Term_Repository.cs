using Maryland_Comprehensive_Secondary_School_Api.Hi_De_Folder;
using Maryland_Comprehensive_Secondary_School_Api.MCSS_Database;
using Maryland_Comprehensive_Secondary_School_Api.Models;
using Maryland_Comprehensive_Secondary_School_Api.Repository.Mcss_Repository;
using Microsoft.EntityFrameworkCore;

namespace Maryland_Comprehensive_Secondary_School_Api.Repository.Term_Repository
{
    public class Term_Repository : Mcss_Repository<Term>, ITerm_Repository
    {
        private readonly Mcss_Db _mcss_Db;
        private readonly IHi_De_Creator _hi_De_Creator;

        public Term_Repository(Mcss_Db mcss_Db, IHi_De_Creator hi_De_Creator) : base(mcss_Db)
        {
            _mcss_Db = mcss_Db;
            _hi_De_Creator = hi_De_Creator;
        }
        public async Task<Term> Get_Term_By_Id_Async(Guid id)
        {
            var term = await _mcss_Db.terms.FirstOrDefaultAsync(term => term.Term_Id == _hi_De_Creator.Extractor(id));
            if (term == null)
            {
                throw new Exception();
            }
            return term;
        }

        public async Task<Term> Get_Term_By_Id_With_No_Tracking_Async(Guid id)
        {
            var term = await _mcss_Db.terms.AsNoTracking().FirstOrDefaultAsync(term => term.Term_Id == _hi_De_Creator.Extractor(id));
            if (term == null)
            {
                throw new Exception();
            }
            return term;
        }


    }
}
