namespace LoopedAPI.Utilities;

public interface ISoftDeletable
{
    bool IsDeleted { get; set; }
    DateTimeOffset? DeletedOnUtc { get; set; }

    public void Undo()
    {
        IsDeleted = false;
        DeletedOnUtc = null;
    }
}