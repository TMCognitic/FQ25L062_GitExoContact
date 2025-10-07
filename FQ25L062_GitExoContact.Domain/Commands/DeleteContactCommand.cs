using BStorm.Tools.CommandQuerySeparation.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FQ25L062_GitExoContact.Domain.Commands
{
    public class DeleteContactCommand : ICommandDefinition
    {
        public int Id { get; }
        public int UserId { get; }
        public DeleteContactCommand(int id, int userId)
        {
            Id = id;
            UserId = userId;
        }
    }
}
