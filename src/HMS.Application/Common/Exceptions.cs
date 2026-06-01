namespace HMS.Application.Common;

public class HospitalException : Exception
{
    public HospitalException(string message) : base(message)
    {
    }
}

public sealed class NotFoundException : HospitalException
{
    public NotFoundException(string resource, Guid id) : base($"{resource} with id '{id}' was not found.")
    {
    }
}

public sealed class ConflictException : HospitalException
{
    public ConflictException(string message) : base(message)
    {
    }
}

public sealed class UnauthorizedAccessAppException : HospitalException
{
    public UnauthorizedAccessAppException(string message) : base(message)
    {
    }
}
