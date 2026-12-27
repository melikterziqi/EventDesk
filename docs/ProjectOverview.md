# Project overview

## Purpose

Clubs, student groups and small venues often manage events with a spreadsheet and a paper guest list. That makes it easy to sell too many seats, to let one ticket in twice, or to lose track of refunds. EventDesk keeps events, attendees and tickets together and checks these rules automatically.

## Screens

| Screen | What it does |
| --- | --- |
| Dashboard | Shows the main numbers, the next events and how full they are |
| Events | Add, edit, search, filter, cancel, delete and export events |
| Attendees | Add, edit, search, delete, import and export attendees |
| Tickets | Sell, search, filter, refund and export tickets |
| Check-in | Accept a ticket code at the door, or undo a mistake |
| Reports | Revenue, occupancy, attendance and refunds for a chosen period |
| Help and data | Short instructions, backup, restore, sample data and theme |

## Rules the application enforces

- An event cannot sell more tickets than it has seats, and its seats cannot be reduced below the tickets sold.
- One attendee can hold one active ticket per event.
- Tickets are sold only for upcoming events.
- A code can be used once. Refunded tickets are refused at the door.
- Cancelling an event marks all its tickets as refunded.
- Events and attendees with tickets cannot be deleted, so the sales history stays complete.
- The price paid is stored with the ticket, so a later price change does not alter past revenue.

Prices depend on the ticket type: Standard is 100% of the base price, VIP 150% and Student 70%.

## Technology

- C# and Windows Forms on .NET Framework 4.7.2
- JSON file storage with the built-in `DataContractJsonSerializer`
- Charts drawn with GDI+
- No external packages

## Structure

```mermaid
flowchart TD
    UI["EventDesk.App: pages, dialogs, charts"] --> S["Services: rules and calculations"]
    S --> V["Validation"]
    S --> C["DataContext: data in memory"]
    C --> I["IDataStore"]
    I --> J["JsonDataStore: eventdesk.json"]
    T["EventDesk.Tests"] --> S
```

## Limits

- One user on one computer at a time.
- Refunds are recorded; the application does not move money.
- Ticket codes are typed by hand; there is no barcode scanner.
