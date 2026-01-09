using MyShope.Models.models;
using MyShope.Models.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyShop.DataAccess.Repoimplimantion
{
    public class ApplicationUserRepo : GenericRepository<ApplicationUser>, IRepoApplicationUSer
    {
        private readonly AppDbContext _appDbContext;
        public ApplicationUserRepo(AppDbContext appDbContext) : base(appDbContext)
        {
        }
    }
}
