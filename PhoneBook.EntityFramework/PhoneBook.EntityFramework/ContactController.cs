


using Microsoft.EntityFrameworkCore;
using Spectre.Console;

namespace PhoneBook.EntityFramework
{
    internal class ContactController
    {
        private readonly DbContextOptions<ContactsContext> _options;

        public ContactController(DbContextOptions<ContactsContext> options)
        {
            _options = options;
        }
        internal void AddContact(string name, string email, string phone)
        {

            using var db = new ContactsContext(_options);
            db.Add(new Contact { Name = name, Email = email, Phone = phone });
            db.SaveChanges();

        }

        internal void DeleteContact(Contact contact)
        {
            using var db = new ContactsContext(_options);
            db.Remove(contact);
            db.SaveChanges();

        }

        internal void UpdateContact(Contact contact)
        {
            using var db = new ContactsContext(_options);
            db.Update(contact);

            db.SaveChanges();


        }

        internal List<Contact> ViewAllContacts()
        {
            using var db = new ContactsContext(_options);

            var contacts = db.Contacts.ToList();
            //access db, create variable that returns what the method is asking for 
            //in this case all the contacts in the db in a list
            return contacts;
        }
        internal Contact ViewContactById(int id)
        {
            using var db = new ContactsContext(_options);
                var contact = db.Contacts.SingleOrDefault(x => x.Id == id);
            //using LINQ to check if contact id matches the id passed into the method.

            //access db, create variable that returns what the method is asking for 
            //in this caase a single contact 
            return contact; 
        }

    }
}
