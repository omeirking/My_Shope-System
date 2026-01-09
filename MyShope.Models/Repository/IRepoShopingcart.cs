using MyShope.Models.DTOModels;
using MyShope.Models.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyShope.Models.Repository
{
    public interface IRepoShopingcart :IGenericRepository<ShoppingCart>
    {
        int increaseCount(ShoppingCart shopingcart, int Count);
        int DecreseCount(ShoppingCart shopingcart, int Count);
    }
}
