using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FQ25L062_GitExoContact.Domain.Entities
{
    public class Contact
    {
        public int Id { get; }
        public string Nom { get; }
        public string Prenom { get; }
        public string Email { get; }
        public int UserId { get; }

        public Contact(int id, string nom, string prenom, string email, int userId)
        {
            Id = id;
            Nom = nom;
            Prenom = prenom;
            Email = email;
            UserId = userId;
        }
    }
}
