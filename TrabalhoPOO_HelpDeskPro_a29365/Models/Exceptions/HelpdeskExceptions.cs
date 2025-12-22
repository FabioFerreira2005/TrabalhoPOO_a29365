namespace TrabalhoPOO_HelpDeskPro_a29365.Models.Exceptions
{
    // Exception used when use tries to create a user that already exists.
    public class UserAlreadyExistsException : Exception
    {
        public UserAlreadyExistsException(string username)
            //base will be the default message when triggering the exception.
            : base($"O utilizador '{username}' já existe no sistema.") { }
    }

    // Exception for failed login attempts.
    public class InvalidLoginException : Exception
    {
        public InvalidLoginException() 
            : base("Username ou Password incorretos.") { }
    }
}
