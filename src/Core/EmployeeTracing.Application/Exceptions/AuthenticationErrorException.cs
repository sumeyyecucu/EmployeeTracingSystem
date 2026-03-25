namespace EmployeeTracing.Application.Exceptions;

public class AuthenticationErrorException : Exception
{
    public AuthenticationErrorException () :base("Username or email is not correct!")
    {
        
    }
    public AuthenticationErrorException(string message) : base(message)
    {
        
    }
    public AuthenticationErrorException(string message, Exception innerException) : base(message, innerException)
    {
        
    }
}