namespace RecordShop;

using System.Diagnostics;
using RecordShop.Domain;
using RecordShop.Events;
using RecordShop.Loggers;

public class RecordCollector(string name, IRSLogger logger) : IDisposable
{
    private readonly HashSet<RecordStore> _subscribedStores = [];
    private readonly object _lock = new();
    private bool _disposed = false;
    public string Name { get; } = name;

    private void OnRecordSold(object? sender, RecordEventArgs e)
    {
        if (sender is not RecordStore store) return;

        var typeText = e.Record switch
        {
            Album => "an album",
            MusicSingle => "a single",
            EP => "an EP",
            _ => throw new UnreachableException()
        };

        logger.Log(
            $"{Name} heard about {typeText} being sold from {store.Name}: " +
            $"{e.Record.Title} by {e.Record.Artist}"
        );
    }

    public void SubscribeToStores(params RecordStore[] stores)
    {
        foreach (var store in stores)
        {
            SubscribeToStore(store);
        }
    }

    public void SubscribeToStore(RecordStore store)
    {
        lock (_lock)
        {
            if (!_subscribedStores.Add(store))
            {
                logger.Log($"{Name} is already subscribed to {store.Name}");
                return;
            }
            store.RecordSold += OnRecordSold;

            logger.Log($"{Name} is now subscribed to {store.Name}");
        }
    }

    public void UnsubscribeFromAllStores()
    {
        lock (_lock)
        {
            foreach (var store in _subscribedStores)
            {
                store.RecordSold -= OnRecordSold;
                logger.Log($"{Name} has unsubscribed from {store.Name}");
            }
            _subscribedStores.Clear();
        }
    }

    public void UnsubscribeFromStores(params RecordStore[] stores)
    {
        foreach (var store in stores)
        {
            UnsubscribeFromStore(store);
        }
    }

    public void UnsubscribeFromStore(RecordStore store)
    {
        lock (_lock)
        {
            if (!_subscribedStores.Remove(store))
            {
                logger.Log($"{Name} wasn't subscribed to {store.Name}");
                return;
            }
            store.RecordSold -= OnRecordSold;
            logger.Log($"{Name} has unsubscribed from {store.Name}");
        }
    }

    public void Dispose()
    {
        Dispose(true);
        //Help garbage collection by preventing the finalizer from running, 
        //since we've already cleaned up resources.
        GC.SuppressFinalize(this);
    }

    private void Dispose(bool disposing)
    {
        if (_disposed) return;
        if (disposing)
        {
            // Clean up managed resources
            UnsubscribeFromAllStores();
        }
        // Clean up unmanaged resources if there were any (not in this example)
        _disposed = true;
    }

    ~RecordCollector()
    {
        Dispose(false);
    }
}