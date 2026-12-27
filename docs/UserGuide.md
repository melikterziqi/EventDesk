# User guide

## First start

EventDesk asks whether to load sample data. Choose **Yes** to try the application, or **No** to start empty. Every change is saved automatically; the time of the last save is shown at the bottom of the window.

Click a column heading in any table to sort it.

## Dashboard

![Dashboard](images/dashboard.png)

The boxes show upcoming events, active tickets, revenue and the attendance at past events. Below them are the next events and how many seats are sold.

## Create and manage events

![Events](images/events.png)

1. Open **Events** and choose **New event**.
2. Enter the name, category, venue, start, seats and base price.
3. Choose **Save event**. If something is missing, a message explains what to correct.

![Event form](images/event-form.png)

- Double-click an event, or choose **Edit**, to change it.
- Type in **Search**, or choose a category or status, to filter the list.
- **Cancel event** marks its tickets as refunded. **Delete** works only for events that never sold a ticket.

## Manage attendees

![Attendees](images/attendees.png)

Choose **New attendee** and enter a name and an email address. The phone number is optional.

To add many people at once, choose **Import CSV**. The first row of the file must contain the column names:

```
FullName,Email,Phone
Leyla Aydin,leyla.aydin@example.com,+90 555 000 1122
```

Rows with mistakes are skipped and listed afterwards. Try it with `docs/sample-attendees.csv`: two people are imported and one row is skipped.

## Sell a ticket

![Sell ticket](images/sell-ticket.png)

1. Open **Tickets** and choose **Sell ticket**.
2. Choose the event, the attendee and the ticket type. The price is shown below.
3. Choose **Sell ticket**. The ticket code appears; give it to the attendee.

![Tickets](images/tickets.png)

**Copy code** copies the code of the selected ticket. **Refund** frees the seat.

## Check guests in

![Check-in](images/check-in.png)

1. Open **Check-in**.
2. Type the ticket code and press **Enter**.
3. Green text means the guest can enter. Red text explains why not.

If you checked in the wrong guest, select the row and choose **Undo check-in**.

## Reports

![Reports](images/reports.png)

Choose the first and last date. The charts and the table show all events that start in that period. **Export CSV** saves the table for Excel.

## Backup and theme

![Help and data](images/help.png)

In **Help and data** you can save a backup, restore one, load the sample data again and switch to the dark theme. Restoring a backup or loading sample data replaces the current data.

![Dark theme](images/dashboard-dark.png)

## Problems

| Message | What to do |
| --- | --- |
| The data file could not be read, so the previous saved version was loaded | Check the latest changes. The damaged file is kept in the data folder. |
| The change could not be written to disk | Free some disk space or close programs that use the file, then make another change. |
| The file could not be opened or saved | Close the file in Excel and try again. |
