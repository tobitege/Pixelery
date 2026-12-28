namespace Pixelery.Updates;

public enum UpdateCheckFailure
{
    Http,
    Signature,
    InvalidFeed
}

/// <summary>Identifies the failed update check stage and carries a detail suitable for a local diagnostic log.</summary>
public sealed class UpdateCheckException : Exception
{
    internal UpdateCheckException(UpdateCheckFailure failure, string detail, Exception? innerException = null)
        : base(detail, innerException) => Failure = failure;

    public UpdateCheckFailure Failure { get; }
}
