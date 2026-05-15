namespace RecordShop.Tests;

using RecordShop.Domain;
using RecordShop.Repositories;

public class RecordRepositoryTests : IDisposable
{
    private readonly RecordRepository _repo = new("Data Source=:memory:");

    [Fact]
    public void Save_And_GetAll_ReturnsCorrectRecords() { 

        //Arrange
        var album = new Album("Test Album", "Test Artist");
        var single = new MusicSingle("Test Single", "Test Artist");
        var ep = new EP("Test EP", "Test Artist");

        //Act
        _repo.Save(album);
        _repo.Save(single);
        _repo.Save(ep);

        var results = _repo.GetAll();

        //Assert
        Assert.Equal(3, results.Count());
        Assert.Contains(results, r => r is Album a && a.Title == "Test Album" && a.Artist == "Test Artist");
        Assert.Contains(results, r => r is MusicSingle s && s.Title == "Test Single" && s.Artist == "Test Artist");
        Assert.Contains(results, r => r is EP e && e.Title == "Test EP" && e.Artist == "Test Artist");

    }

    [Fact]
    public void GetAll_WhenEmpty_ReturnsEmptyCollection() 
    { 
        //Act
        var results = _repo.GetAll();

        //Assert
        Assert.Empty(results);
    }

    [Fact]
    public void Save_PersistsArtistCorrectly() 
    { 
        //Arrange
        var album = new Album("Test Album", "Test Artist");
        _repo.Save(album);

        //Act
        var results = _repo.GetAll().Single();

        //Assert
        Assert.Equal("Test Artist", results.Artist);
    }


    public void Dispose() => _repo.Dispose();

}
