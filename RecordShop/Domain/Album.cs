namespace RecordShop.Domain;
public sealed record Album(string Title, string Artist) : RecordBase(Title, Artist);
