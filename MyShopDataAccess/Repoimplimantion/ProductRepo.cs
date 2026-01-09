using MyShope.Models.models;
using MyShope.Models.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MyShop.DataAccess.Repoimplimantion
{
    public class ProductRepo : GenericRepository<Produtc>, IRepoProduct
    {
        private readonly AppDbContext _appDbContext;
        public ProductRepo(AppDbContext appDbContext) : base(appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public void Update(Produtc product)
        {
            var ProductInDb = _appDbContext.Products.SingleOrDefault(t => t.Id == product.Id);
            if (ProductInDb != null) 
            {
                ProductInDb.Name = product.Name;
                ProductInDb.Price = product.Price;
                ProductInDb.Photo = product.Photo;
                ProductInDb.CategoryId = product.CategoryId;
                ProductInDb.Description = product.Description;
                ProductInDb.Description = product.Description;
                ProductInDb.DateTime = DateTime.UtcNow;

            }
        }
    }
}
