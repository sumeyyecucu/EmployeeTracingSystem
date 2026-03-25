namespace EmployeeTracing.Application.Exceptions;

public class NotFoundUserException : Exception
{
    public NotFoundUserException () :base("Username or email is not correct!")
    {
        
    }
    public NotFoundUserException(string message) : base(message)
    {
        
    }
    public NotFoundUserException(string message, Exception innerException) : base(message, innerException)
    {
        
    }
}