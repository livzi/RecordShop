namespace RecordShop.Services;

using RecordShop.Domain;

public class StockService : IStockService
{
    public bool IsInStock(RecordBase record) => true;
}
