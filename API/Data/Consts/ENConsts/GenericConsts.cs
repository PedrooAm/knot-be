namespace API.Data.Consts.ENConsts
{
    public class GenericConsts
    {
        public static class Errors
        {
            public const string EmailAlreadyTaken = "This email was already taken.";
            public const string UserPasswordIncorrect = "The email or password you entered is incorrect.";
            public const string UnableGetEntity = "Unable to get the entity";
        }

        public static class RequestModels
        {
            public const string ValidEmail = "Please enter a valid email address.";
            public const string ValidPasswordFormat = "Passwords must contains at least 8 characters and contain at least one uppercase letter and numbers.";
        }

        public static class ApiResponses
        {
            public const string EntityCreated = "Entity created successfully";
        }
    }
}
