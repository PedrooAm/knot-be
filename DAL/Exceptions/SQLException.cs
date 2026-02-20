using DAL.Data.Consts.ENConsts;
using Microsoft.EntityFrameworkCore;

namespace DAL.Exceptions
{
    public class SqlException : CustomException
    {
        public static string? EntityName { get; set; }
        private static SQLExceptionType SqlExceptionType { get; set; }
        private static string? ForeignKey { get; set; }

        public SqlException(DbUpdateException ex, string entityName) : base(GetExceptionMessage(ex, entityName))
        {
        }

        public SqlException(SQLExceptionType type, string entityName) : base(GetExceptionMessage(type, entityName))
        {
        }

        private static string GetExceptionMessage(DbUpdateException ex, string entityName)
        {
            var innerException = ex.InnerException;

            EntityName = entityName;

            SqlExceptionType = SQLExceptionType.Other;

            if (innerException is Microsoft.Data.SqlClient.SqlException sqlException)
            {
                if (sqlException.Number == 547)
                {
                    SqlExceptionType = SQLExceptionType.ForeignKeyViolation;

                    ForeignKey = sqlException.Message.Split("FK_").Last().Split(" ")[0];
                }
                else if (sqlException.Number == 2601 || sqlException.Number == 2627)
                {
                    SqlExceptionType = SQLExceptionType.DuplicateEntity;
                }
            }

            return GetExceptionMessage(SqlExceptionType, entityName);
        }

        private static string GetExceptionMessage(SQLExceptionType type, string entityName)
        {
            SqlExceptionType = type;

            EntityName = entityName;

            var message = type switch
            {
                SQLExceptionType.ForeignKeyViolation => string.Format(GenericConsts.SqlExceptions.ForeignKeyException,
                    ForeignKey),
                SQLExceptionType.DuplicateEntity => string.Format(GenericConsts.SqlExceptions.DuplicateEntityFormat,
                    entityName),
                _ => GenericConsts.SqlExceptions.Generic
            };

            return message;
        }

        public enum SQLExceptionType
        {
            ForeignKeyViolation,
            DuplicateEntity,
            Other
        }
    }

}
