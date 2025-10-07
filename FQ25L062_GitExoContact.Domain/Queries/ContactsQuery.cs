using BStorm.Tools.CommandQuerySeparation.Queries;
using FQ25L062_GitExoContact.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FQ25L062_GitExoContact.Domain.Queries
{
    public class ContactsQuery : IQueryDefinition<IEnumerable<Contact>>
    {
        public int UserId { get; }

        public ContactsQuery(int userId)
        {
            UserId = userId;
        }
    }
}
