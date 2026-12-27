# Code explanation

## Three projects

| Project | Contents |
| --- | --- |
| `EventDesk.Core` | Models, storage, validation and services. It knows nothing about windows or buttons. |
| `EventDesk.App` | The Windows Forms user interface. It shows data and passes actions to the services. |
| `EventDesk.Tests` | 27 automated tests for the rules and the file storage. |

Because the rules are not inside the forms, they can be tested without opening a window, and every screen follows the same rules.

## Main classes

**Models.** `EventItem`, `Attendee` and `Ticket` inherit from `Entity`, which gives each record a unique `Id`. A `Ticket` connects one event with one attendee. `EventRow`, `AttendeeRow`, `TicketRow` and `EventReportRow` are DTOs: flat objects made for the tables on screen.

**Storage.** `IDataStore` describes loading and saving. `JsonDataStore` implements it with a file, and `MemoryStore` in the tests implements it without one. `DataContext` holds the loaded data that all services share.

**Services.**

| Class | Responsibility |
| --- | --- |
| `EventService` | Event CRUD, search, cancelling |
| `AttendeeService` | Attendee CRUD, search, CSV import |
| `TicketService` | Selling, refunding, check-in, codes |
| `TicketPricing` | Price of each ticket type |
| `StatisticsService` | Dashboard and report numbers |
| `BackupService` | Backup and restore |
| `Csv` | Reading and writing CSV text |

**User interface.** `MainForm` contains the menu and shows one page at a time. Each page is a `UserControl` that implements `IPage`. `AppServices` creates the services once and passes them to the pages. `Theme` holds all colours. `StatCard` and `BarChart` are custom controls that draw themselves in `OnPaint`.

## Example: what happens when a ticket is sold

1. The user clicks **Sell ticket**, and `btnSell_Click` in `TicketsPage` opens `SellTicketForm`.
2. Changing the event or the type raises `SelectedIndexChanged`, and `Selection_Changed` shows the new price.
3. `btnSave_Click` calls `TicketService.SellAsync`.
4. The service checks the rules. If one is broken, it throws a `BusinessRuleException`, and the form shows the message and stays open.
5. Otherwise it creates the ticket and calls `DataContext.SaveAsync`.
6. The form closes, and `TicketsPage` reloads its table and selects the new ticket.

## Events used

| Event | Where |
| --- | --- |
| `Click` | All buttons; the menu buttons share `NavButton_Click` |
| `TextChanged`, `SelectedIndexChanged`, `ValueChanged` | Search and filters react immediately |
| `CellDoubleClick` | Opens the edit form |
| `CellFormatting` | Shows `CheckedIn` as "Checked in" |
| `KeyDown` | Enter key on the check-in page |
| `Load`, `FormClosing` | Loads the data; waits for a running save before closing |
| `DataContext.Saved` | Our own event; updates the save time in the main window |

## How data is saved

The file is `%AppData%\EventDesk\eventdesk.json`.

1. The data is converted to JSON.
2. It is written to a temporary file.
3. `File.Replace` swaps the temporary file with the real one and keeps the old version as `.bak`.

If the program stops during step 2, the real file is untouched. If the real file is damaged, `JsonDataStore` loads the backup and tells the user. A `SemaphoreSlim` makes sure that two saves never write at the same time.

File work runs with `async` and `await`, so the window does not freeze.

## Errors

| Type | Meaning |
| --- | --- |
| `ValidationException` | Wrong input; each problem is marked next to its field |
| `BusinessRuleException` | The input is fine, but the action is not allowed |
| `StorageException` | A file could not be written |

All three inherit from `UserFacingException`, so one `catch` in `Ui.TryAsync` can show them as a message. Anything unexpected is handled in `Program.cs`, which writes it to `errors.log` and keeps the application open.

## Object-oriented principles

- **Inheritance:** the models share `Entity`; the exceptions share `UserFacingException`.
- **Encapsulation:** forms get copies of records and can only save through a service.
- **Abstraction and polymorphism:** services use `IDataStore`; `MainForm` treats every page as an `IPage`.
- **Reuse:** the generic `SortableBindingList<T>` and `Option<T>` work with any type.
