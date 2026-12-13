using Microsoft.EntityFrameworkCore;
namespace PhoneBook.EntityFramework;


internal class ContactsContext : DbContext
{
    public DbSet<Contact> Contacts { get; set; }
    

        public ContactsContext(DbContextOptions<ContactsContext> options) 
        : base(options) { }

        
}
