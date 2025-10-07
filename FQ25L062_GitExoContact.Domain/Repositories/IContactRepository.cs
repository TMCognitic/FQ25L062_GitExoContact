using BStorm.Tools.CommandQuerySeparation.Commands;
using FQ25L062_GitExoContact.Domain.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FQ25L062_GitExoContact.Domain.Repositories
{
    public interface IContactRepository : 
        ICommandHandler<CreateContactCommand>
    {
    }
}
