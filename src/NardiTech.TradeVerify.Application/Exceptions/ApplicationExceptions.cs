namespace NardiTech.TradeVerify.Application.Exceptions;

public sealed class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}

public class ConflictException : Exception
{
    public ConflictException(string message) : base(message)
    {
    }
}

/// <summary>Another request changed the same row after it was read. Nothing was saved.</summary>
public sealed class ConcurrentUpdateException : ConflictException
{
    public ConcurrentUpdateException() : base("Another request changed this record at the same time. Read it again and retry.")
    {
    }
}
