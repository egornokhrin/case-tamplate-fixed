namespace MSL.Errors;

public abstract class ApplicationExceptionBase : Exception
{
    protected ApplicationExceptionBase(string message) : base(message) { }
    protected ApplicationExceptionBase(string message, Exception innerException) : base(message, innerException) { }
}

public sealed class AuthenticationFailedException : ApplicationExceptionBase
{
    public AuthenticationFailedException() : base("Не удалось выполнить вход. Проверьте логин и пароль.") { }
}

public sealed class AccessDeniedException : ApplicationExceptionBase
{
    public AccessDeniedException(string message) : base(message) { }
}

public sealed class DomainValidationException : ApplicationExceptionBase
{
    public DomainValidationException(string message) : base(message) { }
}

public sealed class DataIntegrityException : ApplicationExceptionBase
{
    public DataIntegrityException(string message) : base(message) { }
    public DataIntegrityException(string message, Exception innerException) : base(message, innerException) { }
}
