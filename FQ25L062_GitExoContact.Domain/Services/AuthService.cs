using BStorm.Tools.CommandQuerySeparation.Results;
using FQ25L062_GitExoContact.Domain.Commands;
using FQ25L062_GitExoContact.Domain.Entities;
using FQ25L062_GitExoContact.Domain.Queries;
using FQ25L062_GitExoContact.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FQ25L062_GitExoContact.Domain.Services
{
    public class AuthService : IAuthRepository
    {
        private IList<User> _users;

        public AuthService(IList<User> users)
        {
            _users = users;
        }

        public ICqsResult Execute(RegisterCommand command)
        {
            int newId = (_users.Count == 0) ? 1 : _users.Max(u => u.Id) + 1;
            _users.Add(new User(newId, command.Email, command.Passwd));
            return ICqsResult.Success();
        }

        public ICqsResult<User> Execute(LoginQuery query)
        {
            User? user = _users.SingleOrDefault(u => u.Email == query.Email && u.Passwd == query.Passwd);

            if (user is null)
                return ICqsResult<User>.Failure("Email ou Mot de passe invalide...", null);

            return ICqsResult<User>.Success(user);
        }
    }
}
