using BStorm.Tools.CommandQuerySeparation.Queries;
using FQ25L062_GitExoContact.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FQ25L062_GitExoContact.Domain.Queries
{
    public class LoginQuery : IQueryDefinition<User>
    {
        public string Email { get; }
        public string Passwd { get; }
        public LoginQuery(string email, string passwd)
        {
            Email = email;
            Passwd = passwd;
        }
    }
}
