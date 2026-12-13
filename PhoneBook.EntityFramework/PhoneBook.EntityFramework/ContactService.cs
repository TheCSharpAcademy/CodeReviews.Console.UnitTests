using Spectre.Console;

namespace PhoneBook.EntityFramework
{
    internal class ContactService
    {
        private readonly ContactController _controller;

        public ContactService(ContactController controller)
        {
            _controller = controller;
        }
        internal void InsertContact()
        {
            var name = AnsiConsole.Ask<string>("Contacts Name: ");

            string email;
            do
            {
                email = AnsiConsole.Ask<string>("Contacts Email (format: example@domain.com): ");
                if (!Validation.IsValidEmail(email))
                    AnsiConsole.MarkupLine("[red]Invalid email. Expected format: example@domain.com[/]");
            } while (!Validation.IsValidEmail(email));

            string phone;
            do
            {
                phone = AnsiConsole.Ask<string>("Contacts Phone Number (format: +447911123456): ");
                if (!Validation.IsValidPhone(phone))
                    AnsiConsole.MarkupLine("[red]Invalid phone. Expected format: +447911123456[/]");
            } while (!Validation.IsValidPhone(phone));

            _controller.AddContact(name, email, phone);
        }

        internal void DeleteContact()
        {
            var contact = GetContactOptionInput();
            if (contact == null)
            {
                return;
            }
            _controller.DeleteContact(contact);
        }

        internal void UpdateContact()
        {
            var contact = GetContactOptionInput();

            if (contact == null)
            {
                return;
            }

            contact.Name = AnsiConsole.Ask<string>("Contacts new Name: ");

            do
            {
                contact.Email = AnsiConsole.Ask<string>("Contacts new Email (format: example@domain.com): ");

                if (!Validation.IsValidEmail(contact.Email))
                    AnsiConsole.MarkupLine("[red]Invalid email. Expected format: example@domain.com[/]");

            } while (!Validation.IsValidEmail(contact.Email));

            do
            {
                contact.Phone = AnsiConsole.Ask<string>("Contacts new Phone (format: +447911123456): ");

                if (!Validation.IsValidPhone(contact.Phone))
                    AnsiConsole.MarkupLine("[red]Invalid phone. Expected format: +447911123456[/]");

            } while (!Validation.IsValidPhone(contact.Phone));

            _controller.UpdateContact(contact);
        }

        internal void ViewAllContacts()
        {
            var contacts = _controller.ViewAllContacts();
            UserInterface.ShowContactTable(contacts);
        }

        internal void ViewContacts()
        {
            var contact = GetContactOptionInput();

            if (contact == null)
            {
                return;
            }
            UserInterface.ShowContact(contact);
        }

        private Contact GetContactOptionInput()
        {
            var contacts = _controller.ViewAllContacts();

            var option = AnsiConsole.Prompt(new SelectionPrompt<Contact>()
                .Title("Choose Contact")
                .UseConverter(contact => $"{contact.Name} (ID: {contact.Id})")
                .AddChoices(contacts));

            return _controller.ViewContactById(option.Id);
            //return contact

        }
    }
}
