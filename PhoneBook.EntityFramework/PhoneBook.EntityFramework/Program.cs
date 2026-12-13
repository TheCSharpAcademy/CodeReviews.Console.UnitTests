using Microsoft.EntityFrameworkCore;
using PhoneBook.EntityFramework;
using Spectre.Console;


var options = new DbContextOptionsBuilder<ContactsContext>()
    .UseSqlite("Data Source=contacts.db")
    .Options;

using (var db = new ContactsContext(options))
{
    db.Database.Migrate();
}

var controller = new ContactController(options);
var contactService = new ContactService(controller);


var isRunnning = true;

while (isRunnning)
{
    var option = AnsiConsole.Prompt(
        new SelectionPrompt<MenuOptions>()
        .Title("What would you like to do?")
        .AddChoices(
        MenuOptions.AddContact,
        MenuOptions.DeleteContact,
        MenuOptions.UpdateContact,
        MenuOptions.ViewAllContacts,
        MenuOptions.ViewContact,
        MenuOptions.Quit
            ));


    switch (option)
    {
        case MenuOptions.AddContact:
            contactService.InsertContact();
            break;

        case MenuOptions.DeleteContact:
            contactService.DeleteContact();
            break;

        case MenuOptions.UpdateContact:
            contactService.UpdateContact();
            break;

        case MenuOptions.ViewContact:
            contactService.ViewContacts();
            break;

        case MenuOptions.ViewAllContacts:
            contactService.ViewAllContacts();
            break;

            case MenuOptions.Quit:
            Environment.Exit(0);
                break;
    }
}
enum MenuOptions
{
   AddContact,
   DeleteContact,
   UpdateContact,
   ViewContact,
   ViewAllContacts,
   Quit

}