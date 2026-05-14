using NSubstitute;

using RecordShop.Domain;
using RecordShop.Events;
using RecordShop.Loggers;
using RecordShop.Repositories;
using RecordShop.Services;

namespace RecordShop.Tests;

public class RecordCollectorTests : IDisposable
{
    private readonly IRSLogger _storeLogger;
    private readonly IRecordRepository _repo;
    private readonly IStockService _stockService;
    private readonly IRSLogger _collectorLogger;
    private readonly RecordStore _store;
    private readonly RecordCollector _collector;

    private readonly string _storeName = "Reidy's";
    private readonly string _collectorName = "Stephen Mulhearn";

    public RecordCollectorTests()
    {
        _repo = Substitute.For<IRecordRepository>();

        _stockService = Substitute.For<IStockService>();
        _stockService.IsInStock(Arg.Any<RecordBase>()).Returns(true);
        
        _storeLogger = Substitute.For<IRSLogger>();
        _store = new RecordStore(_storeName, _storeLogger, _stockService, _repo);

        _collectorLogger = Substitute.For<IRSLogger>();
        _collector = new RecordCollector(_collectorName, _collectorLogger);
    }

    [Fact]
    public void CollectorSubscribesToStore_LogsSubscription()
    {
        //Act
        _collector.SubscribeToStore(_store);
        
        //Assert
        _collectorLogger.Received(1).Log(Arg.Is<string>(s => 
            s.Contains("subscribed") &&
            s.Contains(_collectorName) &&
            s.Contains(_storeName)));
    }
    
    [Fact]
    public void CollectorSubscribesToStore_WhenAlreadySubscribed_LogAlreadySubscribed()
    {
        //Arrange
        _collector.SubscribeToStore(_store);
        
        //Act
        _collector.SubscribeToStore(_store);
        
        //Assert
        _collectorLogger.Received(1).Log(Arg.Is<string>(s => 
            s.Contains("already subscribed")));
    }
    
    [Fact]
    public void CollectorSubscribesToStore_WhenAlreadySubscribed_DoesntSubscribeTwice()
    {
        //Arrange
        _collector.SubscribeToStore(_store);
        _collector.SubscribeToStore(_store);

        //Act
        _store.Buy(new Album("The Innocents", "Erasure"));

        //Assert
        _collectorLogger.Received(1).Log(Arg.Is<string>(s => s.Contains("heard about")));
    }
    
    [Fact]
    public void CollectorSubscribesToStore_GetsNotifiedWhenRecordIsSold()
    {
        //Arrange
        var record = new Album("The Innocents", "Erasure");

        RecordEventArgs? raisedEventArgs = null;
        _store.RecordSold += (_, e) => raisedEventArgs = e;
        _collector.SubscribeToStore(_store);

        //Act
        _store.Buy(record);

        //Assert
        Assert.NotNull(raisedEventArgs);
        Assert.Same(record, raisedEventArgs.Record);
    }
    
    [Fact]
    public void UnsubscribeFromStore_StopsNotifications()
    {
        //Arrange
        _collector.SubscribeToStore(_store);
        _collector.UnsubscribeFromStore(_store);

        //Act
        _store.Buy(new Album("The Innocents", "Erasure"));

        //Assert
        _collectorLogger.DidNotReceive().Log(Arg.Is<string>(s => s.Contains("heard about")));
    }

    [Fact]
    public void UnsubscribeFromStore_WhenNotSubscribed_LogsNotSubscribed()
    {
        //Act
        _collector.UnsubscribeFromStore(_store);

        //Assert
        _collectorLogger.Received(1).Log(Arg.Is<string>(s => s.Contains("wasn't subscribed")));
    }

    [Fact]
    public void Dispose_UnsubscribesFromAllStores()
    {
        //Arrange
        var _store2 = new RecordStore("Another Store", 
            Substitute.For<IRSLogger>(), 
            Substitute.For<IStockService>(), 
            _repo);
        _collector.SubscribeToStore(_store);
        _collector.SubscribeToStore(_store2);

        //Act
        _collector.Dispose();
        
        //Assert
        _collectorLogger.Received(1).Log(Arg.Is<string>(s => s.Contains("has unsubscribed from") && s.Contains(_storeName)));
        _collectorLogger.Received(1).Log(Arg.Is<string>(s => s.Contains("has unsubscribed from") && s.Contains(_store2.Name)));
    }

    [Fact]
    public void Dispose_CalledTwice_DoesNotThrow()
    {
        //Act
        _collector.Dispose();
        
        //Assert
        var ex = Record.Exception(() => _collector.Dispose());
        Assert.Null(ex);    
    }

    [Fact]
    public void OnRecordSold_LogsCorrectDetails()
    {
        //Arrange
        _collector.SubscribeToStore(_store);
        var record = new Album("The Innocents", "Erasure");

        //Act
        _store.Buy(record);

        //Assert
        _collectorLogger.Received(1).Log(Arg.Is<string>(s => 
            s.Contains("heard about") &&
            s.Contains(record.Title) &&
            s.Contains(record.Artist) &&
            s.Contains(_storeName)));
    }

    public void Dispose()
    {
        _collector.Dispose();
        GC.SuppressFinalize(this);
    }
}