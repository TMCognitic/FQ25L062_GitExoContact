using BStorm.Tools.CommandQuerySeparation.Commands;
using BStorm.Tools.CommandQuerySeparation.Queries;
using FQ25L062_GitExoContact.Domain.Commands;
using FQ25L062_GitExoContact.Domain.Entities;
using FQ25L062_GitExoContact.Domain.Queries;

namespace FQ25L062_GitExoContact.Domain.Repositories
{
    public interface IAuthRepository :
        ICommandHandler<RegisterCommand>,
        IQueryHandler<LoginQuery, User>
    {       
    }
}
