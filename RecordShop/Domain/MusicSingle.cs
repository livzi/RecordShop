namespace RecordShop.Domain;
public sealed record MusicSingle(string Title, string Artist) : RecordBase(Title, Artist);
