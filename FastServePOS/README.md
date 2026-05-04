# FastServe POS

Windows Forms restaurant management and POS system targeting `.NET Framework 4.6.2`.

## Setup

1. Open `FastServePOS.sln` in Visual Studio 2019/2022.
2. Restore NuGet packages.
3. Build and run the solution.
4. On first run, the app creates `FastServePOS.db` automatically from [FastServePOS.sql](C:\Users\ImerMorina\OneDrive - British Gymnasium of Technology\Desktop\Programim\Restaurant-Management-System\FastServePOS\Database\FastServePOS.sql).
5. Open `FastServePOS.db` in DB Browser for SQLite to inspect or edit data.

## Demo Credentials

- `admin` / `admin123` / PIN `1111`
- `manager` / `manager123` / PIN `2222`
- `waiter1` / `waiter123` / PIN `3333`
- `cashier` / `cashier123` / PIN `4444`
- `kitchen` / `kitchen123` / PIN `5555`

## Notes

- `LoginForm` is the startup entry point.
- `MainForm` opens automatically after successful login.
- The project uses `System.Data.SQLite`.
- No SQL Server dependency remains in the application data layer.
