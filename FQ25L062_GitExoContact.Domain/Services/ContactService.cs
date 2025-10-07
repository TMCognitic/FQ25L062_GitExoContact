using BStorm.Tools.CommandQuerySeparation.Results;
using FQ25L062_GitExoContact.Domain.Commands;
using FQ25L062_GitExoContact.Domain.Entities;
using FQ25L062_GitExoContact.Domain.Queries;
using FQ25L062_GitExoContact.Domain.Repositories;

namespace FQ25L062_GitExoContact.Domain.Services
{
    public class ContactService : IContactRepository
    {
        private readonly IList<Contact> _contacts;

        public ContactService(IList<Contact> contacts)
        {
            _contacts = contacts;
        }

        public ICqsResult Execute(CreateContactCommand command)
        {
            int newId = _contacts.Count == 0 ? 1 : _contacts.Max(c => c.Id) + 1;
            _contacts.Add(new Contact(newId, command.Nom, command.Prenom, command.Email, command.UserId));
            return ICqsResult.Success();
        }

        public ICqsResult<IEnumerable<Contact>> Execute(ContactsQuery query)
        {
            return ICqsResult<IEnumerable<Contact>>.Success(_contacts.Where(c => c.UserId == query.UserId).ToArray());
        }

        public ICqsResult Execute(DeleteContactCommand command)
        {
            Contact? contact = _contacts.SingleOrDefault(c => c.Id == command.Id && c.UserId == command.UserId);

            if (contact is null)
                return ICqsResult.Failure("Contact Not Found");

            _contacts.Remove(contact);
            return ICqsResult.Success();
        }
    }
}
