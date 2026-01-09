

namespace MyShope.Models.Repository
{
    public interface IUnitOfWork:IDisposable
    {
        IRepoCategory Category { get; }
        IRepoProduct Product { get; }
        IRepoShopingcart Shopingcart { get; }
        IRepoOrderDetails OrderDetails { get; }
        IRepoOrderHeader OrderHeader { get; }
        IRepoApplicationUSer ApplicationUSer { get; }

        int Compleate();
    }
}
