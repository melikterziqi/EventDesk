# EventDesk

A Windows Forms application for small event organisers: plan events, register attendees, sell tickets, check guests in at the door and see the results in reports.

Visual Programming project by **Melik Terziqi** and **Alperen Günışık**.

![Dashboard](docs/images/dashboard.png)

## Run it

You need Windows and Visual Studio 2022 or newer with the **.NET desktop development** workload.

1. Open `EventDesk.sln`.
2. Right-click **EventDesk.App** and choose **Set as Startup Project**.
3. Press **F5**. On the first start, choose **Yes** to load the sample data.

If Visual Studio asks for the .NET Framework 4.7.2 targeting pack, add it in the Visual Studio Installer under **Individual components**. No NuGet packages are needed.

To run the tests, set **EventDesk.Tests** as the startup project and press **Ctrl+F5**.

## Features

- Create, edit, search, filter, cancel and delete events
- Attendee list with CSV import and export
- Ticket sales with three price types, limited seats and refunds
- Door check-in with unique codes that work only once
- Dashboard, charts and a report for any period
- Automatic saving to a JSON file, plus backup and restore
- Light and dark theme

## Documentation

- [Project overview](docs/ProjectOverview.md)
- [User guide](docs/UserGuide.md)
- [Code explanation](docs/CodeExplanation.md)
- [Task division](docs/TaskDivision.md)
