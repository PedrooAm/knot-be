using DAL.Data.Consts.ENConsts;

namespace DAL.Exceptions
{
    public class EmailExistsException() : Exception(GenericConsts.Exceptions.EmailAlreadyTaken);
}
