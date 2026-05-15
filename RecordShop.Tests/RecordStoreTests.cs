using System.Diagnostics;
using NSubstitute;
using NSubstitute.ReceivedExtensions;
using RecordShop.Domain;
using RecordShop.Events;
using RecordShop.Loggers;
using RecordShop.Repositories;
using RecordShop.Services;

namespace RecordShop.Tests;

public class RecordStoreTests
{
    private readonly RecordStore _store;
    private readonly IRSLogger _logger;
    private readonly IRecordRepository _repo;
    private readonly IStockService _stockService;
    
    public RecordStoreTests()
    {
        _repo = Substitute.For<IRecordRepository>();
        
        _stockService = Substitute.For<IStockService>();
        _stockService.IsInStock(Arg.Any<RecordBase>()).Returns(true);

        _logger = Substitute.For<IRSLogger>();
        _store = new RecordStore("Reidy's", _logger, _stockService, _repo);

    }
    
    private static RecordBase CreateRecord(string type, string title, string artist) =>
        type switch
        {
            nameof(Album) => new Album(title, artist),
            nameof(MusicSingle) => new MusicSingle(title, artist),
            nameof(EP) => new EP(title, artist),
            _ => throw new UnreachableException()
        };

    [Theory]
    [InlineData(nameof(Album), "The Innocents", "Erasure")]
    [InlineData(nameof(MusicSingle), "Chains of Love", "Erasure")]
    [InlineData(nameof(EP), "Crackers International", "Erasure")]
    public void Buy_RaisesRecordSoldEvent_ForAllRecordTypes(string type, string title, string artist)
    {
        // Arrange
        var record = CreateRecord(type, title, artist);
        RecordEventArgs? raisedEventArgs = null;
        _store.RecordSold += (_, e) => raisedEventArgs = e;

        //Act
        _store.Buy(record);

        //Assert
        Assert.NotNull(raisedEventArgs);
        Assert.Equal(record, raisedEventArgs.Record);
    }

    [Fact]
    public void Buy_RaisesRecordSoldEvent_OnlyOnce()
    {
        //Arrange
        var album = new Album("The Innocents", "Erasure");
        int eventRaisedCount = 0;
        _store.RecordSold += (_, e) => eventRaisedCount++;

        //Act
        _store.Buy(album);

        //Assert
        Assert.Equal(1, eventRaisedCount);
    }

    [Fact]
    public void Buy_RaisesRecordSoldEvent_WithStoreSender()
    {
        //Arrange
        Object? capturedSender = null;
        _store.RecordSold += (sender, _) => capturedSender = sender;

        //Act
        _store.Buy(new Album("The Innocents", "Erasure"));

        //Assert
        Assert.NotNull(capturedSender);
        Assert.Same(_store, capturedSender);
    }

    [Fact]
    public void Buy_SavesRecordToRepository()
    {
        //Arrange
        var record = new Album("The Innocents", "Erasure");
        
        // Act
        _store.Buy(record);

        // Assert
        _repo.Received(1).Save(record);
    }

    [Fact]
    public void Buy_LogsCorrectMessage()
    {
        // Act
        _store.Buy(new Album("The Innocents", "Erasure"));

        // Assert
        _logger.Received(1).Log(Arg.Is<string>(s =>
            s.Contains("Album") &&
            s.Contains("Reidy's") &&
            s.Contains("The Innocents") &&
            s.Contains("Erasure")));
    }

    [Fact]
    public void Buy_WhenOutOfStock_DoesNotRaiseEvent()
    {
        // Arrange — override the default for this specific test
        _stockService.IsInStock(Arg.Any<RecordBase>()).Returns(false);

        // Act
        _store.Buy(new Album("The Innocents", "Erasure"));

        // Assert
        _logger.DidNotReceive().Log(Arg.Is<string>(s => s.Contains("bought")));
    }
    
    [Fact]
    public void Buy_WhenOutOfStock_DoesNotSaveToRepository()
    {
        // Arrange — override the default for this specific test
        _stockService.IsInStock(Arg.Any<RecordBase>()).Returns(false);

        // Act
        _store.Buy(new Album("The Innocents", "Erasure"));

        // Assert
        _repo.DidNotReceive().Save(Arg.Any<RecordBase>());
    }

}