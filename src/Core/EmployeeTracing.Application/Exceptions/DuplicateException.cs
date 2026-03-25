namespace EmployeeTracing.Application.Exceptions;

public class DuplicateException : Exception
{
    public DuplicateException() : base("Duplicate")
    {

    }

    public DuplicateException(string message) : base(message)
    {

    }

    public DuplicateException(string message, Exception innerException) : base(message, innerException)
    {


    }
}