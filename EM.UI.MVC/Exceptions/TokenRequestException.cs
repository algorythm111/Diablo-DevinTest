using System;

namespace EM.UI.MVC.Exceptions
{
    public class TokenRequestException : Exception
    {
        public TokenRequestException()
        {
            
        }

        public TokenRequestException(string message)
            : base(message)
        {
        }

        public TokenRequestException(string message, Exception inner)
            : base(message, inner)
        {
        }

        public TokenExceptionType ExceptionType;
    }
}