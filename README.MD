# Overview

As a software developer, I want to improve my ability to create practical applications that solve real-world problems.
This project gave me an opportunity to develop a Windows desktop application using C# while learning how to organize code, work with files, and interact with external programs.

**DBFZ Version Manager** is a Windows desktop application designed to simplify downloading and installing historical versions of *Dragon Ball FighterZ*.
Normally, downloading an older version of the game requires finding the correct Steam manifest ID and manually using command-line tools.
This application provides a graphical interface where users can select a historical version, download it, and manage their downloaded versions.

The application uses DepotDownloader to retrieve specific game versions through their Steam manifest IDs.
It also allows users to select and validate their game installation directory, remembers their settings, and organizes downloaded versions into separate folders.

My purpose for writing this software was to take a repetitive manual process and turn it into a more accessible application.
I also wanted to gain practical experience with C# by working with classes, objects, methods, loops, conditional statements, JSON serialization, file operations, and asynchronous programming.

[Software Demo Video](https://youtu.be/4MI1b7qKJTc)

# Development Environment

The application was developed using the following tools:

- **Visual Studio 2026** – Main development environment.
- **.NET 10 SDK** – Framework used to build and run the application.
- **Windows Presentation Foundation (WPF)** – Used to create the desktop graphical interface.
- **XAML** – Used to define the application's interface and layout.
- **Git and GitHub** – Used for source control and project hosting.
- **DepotDownloader** – External command-line utility used to download historical Steam game versions.

The programming language used was **C#**. The project uses several built-in .NET libraries:

- `System.IO` – File and directory operations.
- `System.Text.Json` – Reading and writing JSON data.
- `System.Diagnostics` – Starting and monitoring external processes.
- `System.Collections.ObjectModel` – Managing collections displayed in the interface.
- `System.Linq` – Querying and filtering collections.
- `System.Threading.Tasks` – Supporting asynchronous operations.

The application uses custom C# classes, including `GameVersion` and `AppSettings`, to organize version information and user settings.

# Useful Websites

- [Microsoft Learn – C# Documentation](https://learn.microsoft.com/en-us/dotnet/csharp/)
- [Microsoft Learn – WPF Documentation](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/)
- [Microsoft Learn – System.Text.Json](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/overview)
- [Microsoft Learn – File and Directory Operations](https://learn.microsoft.com/en-us/dotnet/standard/io/)
- [DepotDownloader – GitHub Repository](https://github.com/SteamRE/DepotDownloader)
- [SteamDB](https://steamdb.info/) – Used to research historical game versions and manifest information.

# Future Work

- Improve the installation process by thoroughly testing the staging directory and safely replacing existing game files.
- Add better download progress reporting and more detailed error messages.
- Add more historical DBFZ versions and improve how version information is maintained.
- Improve installation recovery in case a file-copy operation fails.
- Add an option to automatically locate the DBFZ Steam installation directory.
- Improve the application's interface and make it easier to distribute through GitHub.
