# Jabil DIDDID Viewer (C# WinForms)

C# version that replicates the Python application `app_diddid.py`.

- Searches the `t_did` table by `diddid`.
- Displays results in a `DataGridView`.
- Highlights specific cells based on conditions:
  - `DIDPTYP == 0` (green).
  - `DIDTRAYPACKAGE == 1` (green).
- Right panel with:
  - `DIDPTYP Package` (combobox with user-friendly labels, but stores only the numeric code).
  - `DIDTRAYPACKAGE` with validation rules:
    - If already 0 or 1, cannot be edited.
    - If different, can be corrected only to 0 or 1.
    - If `0: Tray` is selected in DIDPTYP, forces `DIDTRAYPACKAGE = 1`.
- **Save** button to perform `UPDATE t_did` on these two fields.

## Requirements

- Windows
- .NET 6 SDK (or higher) installed (`dotnet --version`).

## How to Build and Run (CLI)

```powershell
cd "VCS"
dotnet build
bin\Debug\net6.0-windows\DIDViewer.exe
```

If using Visual Studio, simply open `VCS/DIDViewer.csproj` and press **F5**.

## Configuración de conexión SQL

The SQL connection is configured in `MainForm.cs` in the `_bases` array and in `LoginForm.cs` in the `_servers` array.

To configure your database connections:
1. Update the server names and database names in the respective arrays.
2. Enter your NEXIM credentials at login (the application will validate them against the configured servers).
3. Never hardcode passwords in the source code - use the login form to provide credentials securely.