using RecordShop.Domain;

namespace RecordShop.Services;

public interface IStockService
{
    bool IsInStock(RecordBase record);
}