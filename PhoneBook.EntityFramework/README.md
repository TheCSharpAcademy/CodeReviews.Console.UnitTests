# PhoneBook

Console app for managing contacts (add, view, update, delete), built with
C#, EF Core and SQLite, with unit and integration test projects.

## Packages
- .NET 10
- Microsoft.EntityFrameworkCore
- Microsoft.EntityFrameworkCore.Tools
- Microsoft.EntityFrameworkCore.SQlite
- Spectre.Console
- MSTest

### How it works
- Program.cs - shows the menu
- ContactService.cs - handles user input and validation 
- ContactController.cs - does the database work 
- ContactsContext.cs - EF Core talks to SQLite.


## How to run
```
git clone https://github.com/jcisco22/PhoneBook.EntityFramework.git

cd PhoneBook.EntityFramework

# run the app
dotnet run --project PhoneBook.EntityFramework

# run all tests
dotnet test
```

## Project structure
- PhoneBook.EntityFramework – the app
- PhoneBook.UnitTests – tests for the Validation class
- PhoneBook.IntegrationTests – tests for ContactController against a real SQLite database


## Decisions

### Improving Phone Number Validation Through Testing
The original IsValidPhone validation method accepted phone numbers containing between 7 and 15 characters, including digits, spaces and hyphens without requiring the +44 country code. Running tests with multiple phone number inputs helped me catch this.

To resolve this, I modified the regex from ` @"^\+?[\d\s\-]{7,15}$"` to `@"^\+44\d{10}$" ` This changed the validation from accepting a broad range of phone number formats to requiring a UK phone number format beginning with +44, followed by exactly 10 digits.

### Database Configuration and Dependency Injection
Originally ContactsContext hard coded its connection to contacts.db inside OnConfiguring. This meant every instance of the context used the same database, preventing the tests from specifying a separate database.
To resolve this, I refactored the application to use dependency injection. DbContextOptions are now passed into the ContactsContext constructor, allowing the database configuration to be supplied externally. The controller was also refactored to accept the database options through its constructor rather than creating its own database context. This allows the main application to use contacts.db, while the tests can supply a separate temporary database without affecting the application's data.

### SQLite in memory 
The integration tests needed a database, but the brief doesn't allow EF Core's InMemory provider because it doesn't behave like a real SQL database (allowing required fields to be left empty etc). I used SQLite in memory mode. Each test creates a fresh database connection during Setup, which is disposed of during Cleanup. This allows the tests to use a real relational database and enforce constraints, demonstrated by the AddContact_NullName_ThrowsException null name test, where SQLite rejects the contact because its name cannot be null.

### Validation and Data Integrity

The service methods enforce the validation rules defined by the validation methods before allowing contacts to be saved. This means the controller can focus on handling database operations rather than repeating validation checks. I created the unit tests to verify that the validation methods correctly identified valid and invalid inputs, ensuring that incorrect data is rejected before reaching the database. One trade off is that validation is dependent on the service layer being used correctly. If another part of the program bypasses the service and accesses the database directly, these validation rules will not be enforced.

### Testing projects Visibility
Testing methods that are in the program requires them to be accessible to the test projects despite living in different areas of the overall solution. To test the validation methods without changing the visibilty of methods throughout the program I modified the csproj file using the setting InternalsVisibleTo to allow the tests to reach internal classes without making them public.

### Creating the database on startup
When I cloned the repo fresh, the app crashed with "no such table: Contacts". It only worked on my machine because my own contacts.db already existed, because the database file isn't committed no table exists for anyone else. I added Database.Migrate() on startup, which creates the database and applies the migrations, so a fresh clone now starts with an empty, working phonebook without requiring manual database setup.

## Reflection

I learned there is an important distinction between unit testing and integration testing.

Unit testing allows developers to test a single piece of code in isolation whereas integration testing allows us to test multiple components working together.
For example, unit testing allows me to check each validation method independently.
Integration testing allows me to test whether different parts of the application work together correctly. In my PhoneBook.IntegrationTests project, I tested whether contacts could be added, retrieved and saved correctly using SQLite.
I also learned the importance of dependency injection when creating testable applications. Refactoring the ContactController and ContactsContext allowed me to supply a separate database configuration for testing rather than relying on the application's existing database which is key to not mixing test data with purposefully entered data.

Initially, I struggled to understand what a test passing actually meant. For example, I assumed that a tick in Test Explorer meant the result was true. I later understood that a test passes when the actual result matches the expected outcome which is named in the method. What made this click is that we are always testing the scenario of our method therefore, a passing test can mean either that validation accepted the input or correctly rejected it, depending on what the test is checking.