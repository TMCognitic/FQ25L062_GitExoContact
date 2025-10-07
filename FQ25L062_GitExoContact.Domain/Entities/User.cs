using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FQ25L062_GitExoContact.Domain.Entities
{
    public class User
    {
        public int Id { get; }
        public string Email { get; }
        public string Passwd { get; }

        public User(int id, string email, string passwd)
        {
            Id = id;
            Email = email;
            Passwd = passwd;
        }
    }
}
