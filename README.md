# WMAC Time Tracker

A Windows Forms desktop application for recording time spent on client software-development projects. Time entries are associated with a client, project, and contact, and can be exported to an Excel workbook for reporting.

## Features

- Track time with a 15-minute countdown reminder; reset the timer for breaks or lunch without saving an entry.
- Record a description, client, contact, project, billable status, and duration. Override the date and enter a duration manually when needed.
- Manage client, contact, and project records, including editing existing rows and canceling edits. Contacts and projects are associated with a client.
- Filter the main form's contact and project choices according to the selected client.
- Export the current user's entries to a timestamped `.xlsx` report in the Documents folder. Entry dates use `yyyy-MM-dd`; durations display as elapsed hours, minutes, and seconds, including values over 24 hours.
- Minimize the tracker to the Windows notification area.

## Requirements

- Windows and Visual Studio with .NET Framework 4.8 development support.
- SQL Server LocalDB (`(localdb)\MSSQLLocalDB`) or another SQL Server instance accessible to the application.
- SQL Server Management Studio (SSMS) for initial database setup.

## Setup

1. Open `wmacTimeTracker.sln` in Visual Studio.
2. In SSMS, connect to the SQL Server instance the application will use and execute [`Requirements/wmacTimeTracker_create_tables.sql`](Requirements/wmacTimeTracker_create_tables.sql). The script creates the `wmac_widgets` database and its six tables, including the project-to-client association. It can also add that association to an existing database.
3. The default application configuration uses Windows Authentication, LocalDB, and the `wmac_widgets` catalog. To use another server, update the `Source` setting in `wmacTimeTracker/App.config` and run the setup script on that server.
4. Set `wmacTimeTracker` as the startup project, then build and run it from Visual Studio. Use **Manage** to add clients, contacts, and projects before recording time.

For detailed steps, see [`Requirements/Setup-and-Usage.md`](Requirements/Setup-and-Usage.md).

## Using the application

1. Add client records in **Manage**. Add contacts and projects and assign each to its client. Click a row to load it for editing; use **Cancel** to discard edits and return to add mode.
2. On the main form, select a client. Only that client's contacts and projects are offered. Enter a time-entry description and save it. A newly typed project is associated with the selected client.
3. Use **Override** when entering a past date or a manual duration. Use **Reports** to create an Excel export.

Entries are scoped by the `AppUserGuid` setting in `wmacTimeTracker/App.config`. Keep it stable for the same personal data set.

## Database scripts

- `Requirements/wmacTimeTracker_create_tables.sql` creates or updates the schema and seeds the Benford reference values if that table is empty.

## Tests

The `wmacTimeTrackerUnitTests` project contains MSTest unit tests. Build and run the test project from Visual Studio Test Explorer. Some pre-existing tests are placeholders and currently fail with `Assert.Fail()`; see individual test results when running the suite.
