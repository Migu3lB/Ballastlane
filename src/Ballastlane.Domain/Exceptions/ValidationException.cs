namespace Ballastlane.Domain.Exceptions;

public class ValidationException : DomainException
{
    public IReadOnlyList<string> Errors { get; }

    public ValidationException(IEnumerable<string> errors)
        : base(string.Join(" ", errors))
    {
        Errors = errors.ToList().AsReadOnly();
    }

    public ValidationException(string error) : this(new[] { error }) { }
}
