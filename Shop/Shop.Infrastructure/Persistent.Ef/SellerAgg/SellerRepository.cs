using Dapper;
using Shop.Domain.SellerAgg;
using Shop.Domain.SellerAgg.Repository;
using Shop.Infrastructure._Utilities;
using Shop.Infrastructure.Persistent.Dapper;

namespace Shop.Infrastructure.Persistent.Ef.SellerAgg
{
    internal class SellerRepository : BaseRepository<Seller>, ISellerRepository
    {
        private readonly DapperContext _dapperContext;

        public SellerRepository(ShopContext context, DapperContext dapperContext) : base(context)
        {
            _dapperContext = dapperContext;
        }

        //public async Task<InventoryResult?> GetInventoryBy(long id)
        //{
        //    return await Context.Inventories.Where(r => r.Id == id)
        //        .Select(i => new InventoryResult()
        //        {
        //            Count = i.Count,
        //            Id = i.Id,
        //            Price = i.Price,
        //            ProductId = i.ProductId,
        //            SellerId = i.SellerId
        //        }).FirstOrDefaultAsync();
        //}

        public async Task<InventoryResult?> GetInventoryBy(long id)
        {
            using var connection = _dapperContext.CreateConnection();

            var sql = $"Select * From {_dapperContext.Inventories} Where id=@inventoryId";

            return await connection.QueryFirstAsync<InventoryResult>(sql, new { inventoryId = id });
        }
    }
}