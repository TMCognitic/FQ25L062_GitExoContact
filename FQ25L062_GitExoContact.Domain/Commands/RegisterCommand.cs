using BStorm.Tools.CommandQuerySeparation.Commands;

namespace FQ25L062_GitExoContact.Domain.Commands
{
    public class RegisterCommand : ICommandDefinition
    {
        public string Email { get; }
        public string Passwd { get; }
        public RegisterCommand(string email, string passwd)
        {
            Email = email;
            Passwd = passwd;
        }
    }
}
