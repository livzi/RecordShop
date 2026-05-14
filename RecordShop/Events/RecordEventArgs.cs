namespace RecordShop.Events;

using RecordShop.Domain;

public class RecordEventArgs(RecordBase record) : EventArgs
{
    public RecordBase Record { get; } = record;
}