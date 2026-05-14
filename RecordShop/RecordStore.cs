namespace RecordShop;

using System.Diagnostics;
using RecordShop.Domain;
using RecordShop.Events;
using RecordShop.Loggers;
using RecordShop.Repositories;
using RecordShop.Services;

public class RecordStore(string name, IRSLogger logger, IStockService stockService, IRecordRepository repository)
{
    public event EventHandler<RecordEventArgs>? RecordSold;

    public string Name { get; } = name;

    public void Buy(RecordBase record)
    {
        var inStock = stockService.IsInStock(record);
        if (!inStock)
        {
            logger.Log($"Record not in stock: {record.Title} - {record.Artist}");
            return;
        }
        
        var type = record switch
        {
            Album => "Album",
            MusicSingle => "Single",
            EP => "EP",
            _ => throw new UnreachableException()
        };
        
        logger.Log($"{type} bought from {Name} ({record.Title} - {record.Artist})");
        repository.Save(record);
        RecordSold?.Invoke(this, new RecordEventArgs(record));
    }
}
