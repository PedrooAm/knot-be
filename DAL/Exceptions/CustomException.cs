using DAL.Data.Consts.ENConsts;

namespace DAL.Exceptions
{
    public class CustomException : Exception
    {
        protected CustomException() : base(GenericConsts.Exceptions.Generic)
        {
        }

        protected CustomException(string message) : base(message)
        {
        }

        protected CustomException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}
