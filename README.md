# Library Management System

A Windows Forms library management application built with .NET 10, MySQL, and C#.

## Features

- Add, update, delete, and search books
- Manage title, author, category, quantity, price, and cover image path
- Filter books by category
- Preview book covers
- Export book data to CSV
- English and Khmer user interface support
- Khmer-compatible font detection

## Requirements

- Windows
- Visual Studio 2026 or the .NET 10 SDK
- MySQL Server
- .NET 10 Windows Desktop Runtime

## Database setup

1. Start MySQL Server.
2. Open `Library Management System/Schemas.sql` in a MySQL client.
3. Execute the script to create the database, table, price column, and sample records.
4. Check the connection settings in `Library Management System/Program.cs` and update the server, database, username, and password for your environment.

The application also attempts to add the `price` column automatically when it starts, so existing databases can be upgraded without recreating the table.

## Run the application

1. Open `Library Management System.slnx` in Visual Studio.
2. Restore NuGet packages.
3. Confirm that MySQL is running and the connection settings are correct.
4. Build and run the project.

## NuGet packages

- [MySqlConnector](https://www.nuget.org/packages/MySqlConnector)
- [FontAwesome.Sharp](https://www.nuget.org/packages/FontAwesome.Sharp)

## Project structure

```text
Library Management System/
├── Module/       Data models
├── Routes/       Windows Forms and UI logic
├── Serviecs/     Database access code
├── Program.cs    Application entry point
└── Schemas.sql   Database schema and sample data
```

## License

This project is released under the MIT License. See [LICENSE](LICENSE).
