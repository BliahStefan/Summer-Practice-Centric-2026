using Microsoft.AspNetCore.Http;

namespace SP2026.Business.Exceptions
{
    public abstract class AppException : Exception
    {
        public int StatusCode { get; }

        protected AppException(string message, int statusCode) : base(message)
        {
            StatusCode = statusCode;
        }
    }

    public class ConflictException : AppException
    {
        public ConflictException(string message) : base(message, StatusCodes.Status409Conflict)
        {
        }
    }

    public class UnauthorizedException : AppException
    {
        public UnauthorizedException(string message) : base(message, StatusCodes.Status401Unauthorized)
        {
        }
    }

    public class ElementNotFoundException: AppException
    {
        public ElementNotFoundException(string message) : base(message,StatusCodes.Status404NotFound )
        {
        }
    }

    public class DBUpdateException:AppException
    {
        public DBUpdateException(string message) : base(message, StatusCodes.Status500InternalServerError)
        {

        }
    }

    public class DBFetchException : AppException
    {
        public DBFetchException(string message) : base(message, StatusCodes.Status500InternalServerError)
        {

        }
    }

    public class ElementAlreadyExists : AppException
    {
        public ElementAlreadyExists(string message) : base(message, StatusCodes.Status400BadRequest)
        {

        }
    }

}
