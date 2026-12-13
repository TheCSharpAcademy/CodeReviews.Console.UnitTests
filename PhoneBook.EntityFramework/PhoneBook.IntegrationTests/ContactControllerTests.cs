using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PhoneBook.EntityFramework;

namespace PhoneBook.IntegrationTests;

[TestClass]
public class ContactControllerTests
{
    private SqliteConnection _connection = null!;
    private ContactController _controller = null!;

    [TestInitialize]   // runs b4 every test
    public void Setup()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ContactsContext>()
            .UseSqlite(_connection)
            .Options;

        using (var db = new ContactsContext(options))
        {
            db.Database.EnsureCreated();   // builds the Contacts table
        }

        _controller = new ContactController(options);
    }

    [TestCleanup]   // runs AFTER every test
    public void Cleanup()
    {
        _connection.Dispose();   // closing it destroys the test database
    }

    [TestMethod]
    public void AddContact_ValidContact_SavesToDatabase()
    {
        _controller.AddContact("Joel", "joel@example.com", "+447911123456");

        var contacts = _controller.ViewAllContacts();
        Assert.AreEqual(1, contacts.Count);
        Assert.AreEqual("Joel", contacts[0].Name);
    }

    [TestMethod]
    public void DeleteContact_ExistingContact_RemovesIt()
    {
        _controller.AddContact("Joel", "joel@example.com", "+447911123456");
        var contact = _controller.ViewAllContacts()[0];

        _controller.DeleteContact(contact);

        var contacts = _controller.ViewAllContacts();
        Assert.AreEqual(0, contacts.Count);
    }


    [TestMethod]
    public void UpdateContact_ExistingContact_UpdatesContact()
    {

        _controller.AddContact("Joel", "joel@example.com", "+441010101010");
        var contact = _controller.ViewAllContacts()[0];

        contact.Name = "Jacob";
        contact.Email = "jacob@example.com";
        contact.Phone = "+441029018291";
        _controller.UpdateContact(contact);

        var updated = _controller.ViewAllContacts()[0];
        Assert.AreEqual("Jacob", updated.Name);
        Assert.AreEqual("jacob@example.com", updated.Email);
        Assert.AreEqual("+441029018291", updated.Phone);
    }


    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    [DataRow(999)]

    public void ViewContactById_NonExistentId_ReturnsNull(int id)
    {
        _controller.AddContact("Joel", "Joel@example.com", "+440294857610");

        var result = _controller.ViewContactById(id);

        Assert.IsNull(result);
    }

    [TestMethod]
    public void AddContact_NullName_ThrowsException()
    {

        Assert.ThrowsException<DbUpdateException>(
            () => _controller.AddContact(null!, "joel@example.com", "+447911123456"));
    }
}

