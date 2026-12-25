# Local setup and usage

## Database setup

The application is configured for Windows Authentication and the LocalDB instance `(localdb)\MSSQLLocalDB`. In SSMS, connect to that Database Engine, open `wmacTimeTracker_create_tables.sql` from this folder, and execute the whole script. It creates the `wmac_widgets` database and its six tables; it can be run again without adding duplicate tables or Benford rows. Projects can be associated with a client; the script adds that association to an existing database as well.

If you use a different SQL Server instance, update the `Source` value in `wmacTimeTracker\App.config` and connect SSMS to that same instance before running the script. The application catalog is `wmac_widgets`.

## Start tracking

1. Build and run the WinForms project in Visual Studio.
2. Click **Manage**. Add clients first, then contacts and projects. On the **Contacts** and **Projects** tabs, select the associated client. Double-click a row in any list to edit it; save the changes with the **Update** button.
3. On the main form, select a client first. The Contact and Project lists then show only records associated with that client. Enter a description and click **Save**. A new project can be added by typing a project name; it will be associated with the selected client. A new contact may be entered as a single name (for example, `Contact 1`) or as `Last name, First name`; use **Manage** to enter full contact details.
4. The main-form timer counts down to the 15-minute reminder. **Break/Lunch** resets the countdown without saving an entry. Select **Override** to enter a past date and a manual duration in hours (decimals are accepted).
5. **Reports** exports the current user's entries to a timestamped `TimeEntry_*.xlsx` file in Documents, preserving earlier exports. Entry dates display as `yyyy-MM-dd`; durations display as elapsed hours, minutes, and seconds (`[h]:mm:ss`), including durations over 24 hours.

Entries are scoped by the `AppUserGuid` value in `wmacTimeTracker\App.config`; keep it unchanged for this personal database.

## Clear all database data

To honor a full reset, run `wmacTimeTracker_clear_data.sql` in SSMS against the `wmac_widgets` database. This permanently deletes all rows, including time entries, clients, contacts, projects, error logs, and Benford lookup values, and resets their identity counters. To restore the built-in Benford reference values afterward, rerun `wmacTimeTracker_create_tables.sql`; the setup script seeds the Benford values only when that table is empty.
