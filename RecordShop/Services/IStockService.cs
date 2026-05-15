namespace RecordShop.Services;

using RecordShop.Domain;

public interface IStockService
{
    bool IsInStock(RecordBase record);
}