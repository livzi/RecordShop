namespace RecordShop.Repositories;

using RecordShop.Domain;

public interface IRecordRepository
{
    void Save(RecordBase record);
    IEnumerable<RecordBase> GetAll();
}
