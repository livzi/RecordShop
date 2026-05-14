using RecordShop.Domain;

namespace RecordShop.Services;

public class StockService : IStockService
{
    public bool IsInStock(RecordBase record) => true;
}
