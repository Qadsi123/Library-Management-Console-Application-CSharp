Library Management Console Application (C#)

A clean, modular Library Management System built in C# (.NET) using Object-Oriented Programming (OOP) principles, interface-based service architecture, and persistent file storage. 

🚀 Features

Book Management:Add, view, search, update, and remove books from the library inventory.
Persistent File Storage:Automatically reads from and saves book records to a local books.txt file so data persists between sessions.
Clean Architecture:Separates data models (Book.cs), business logic interfaces (ILibraryService.cs), and implementations (LibraryService.cs).
Interactive Console UI:Menu-driven command-line interface for smooth navigation and input handling.

📂 Project Structure

Show Code

Hide Code

Download diagram SVG

ASCII

Library-Management-Console-Application-CSharp/
├── Book.cs                     # Data model representing a book entity
├── ILibraryService.cs          # Interface defining core library operations
├── LibraryService.cs           # Implementation of library logic & file handling
├── Program.cs                  # Application entry point & console menu loop
├── books.txt                   # Local text file database for storing book records
└── Library Management Console Application(Muqaddis Sharafat).csproj

🛠️ Tech Stack

Language: C#
Framework: .NET Console Application
Storage: File I/O (books.txt)
Concepts: OOP, Interfaces, Dependency Abstraction, File Handling

⚙️ How to Run Locally

1. Clone the repository:

bash

git clone https://github.com/Qadsi123/Library-Management-Console-Application-CSharp.git
cd Library-Management-Console-Application-CSharp

2. Build and run the project using .NET CLI:

bash

dotnet run

Copy code text to clipboard.

*(Alternatively, open the .csproj file in **Visual Studio** and press F5 to run).*
