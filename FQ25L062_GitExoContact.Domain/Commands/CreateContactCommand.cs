using BStorm.Tools.CommandQuerySeparation.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FQ25L062_GitExoContact.Domain.Commands
{
    public class CreateContactCommand : ICommandDefinition
    {
        public string Nom { get; }
        public string Prenom { get; }
        public string Email { get; }
        public int UserId { get; }
        public CreateContactCommand(string nom, string prenom, string email, int userId)
        {
            Nom = nom;
            Prenom = prenom;
            Email = email;
            UserId = userId;
        }
    }
}
