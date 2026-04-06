# Notion-Driven Task Tracker Backend

A high-performance, structured backend service built with **ASP.NET Core (8.0)** that synchronizes and manages task data from a **Notion Database**. This project demonstrates a transition from a Python-based script to a professional, scalable C# enterprise architecture.

## 🚀 Features

* **Notion API Integration**: Seamlessly fetches and processes data from a Notion database using the official API.
* **Three-Layer Architecture**: Implemented with a clean separation of concerns using **Controllers**, **Services**, and **Models**.
* **Dependency Injection (DI)**: Utilizes .NET's native DI container to manage service lifecycles and HTTP clients.
* **Dynamic Data Parsing**: Uses **Regular Expressions (Regex)** to dynamically identify and extract user-specific dates and status fields (e.g., `MM/DD(Name)`) from Notion properties.
* **Asynchronous Programming**: Fully leverages `async/await` for non-blocking I/O operations, ensuring high scalability.
* **Swagger/OpenAPI Support**: Includes an interactive API documentation interface for easy testing and integration.

---

## 🏗️ Project Structure

```text
MySimpleBackend/
├── Controllers/         # API Endpoints (Handles HTTP Requests)
│   └── TodoController.cs
├── Services/            # Business Logic & External API Integration
│   ├── INotionService.cs
│   └── NotionService.cs
├── Models/              # Data Objects & Type Definitions
│   └── NotionTask.cs
├── Program.cs           # Application Startup & DI Configuration
└── appsettings.json     # Configuration & Environment Variables
```

---

## 🛠️ Getting Started

### Prerequisites
* [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
* A Notion Integration Token and Database ID ([Notion Developers Portal](https://developers.notion.com/))

### Configuration
1.  **Create an `appsettings.json` file** in the project's root directory.
2.  **Add your Notion credentials** using the following JSON structure:
    ```json
    {
      "Notion": {
        "Token": "your_integration_token_here",
        "DatabaseID": "your_database_id_here"
      }
    }
    ```
    *(Note: Ensure this file is added to your `.gitignore` to prevent leaking sensitive keys.)*

### Execution
1.  **Open your terminal** or command prompt in the project root folder.
2.  **Run the application** by executing:
    ```bash
    dotnet run
    ```
3.  **Explore the API** via the interactive Swagger documentation at:
    `http://localhost:5166/swagger` (The specific port may differ depending on your local environment).

---

## 💡 Technical Evolution

This project represents a complete migration and modernization of a **Python (Requests + ConfigParser)** script into a modern **C# (.NET 8)** enterprise-grade environment:

* **Configuration Management**: Transitioned from a legacy `config.ini` to the robust, hierarchical `appsettings.json` supported by .NET's built-in configuration providers.
* **Architectural Shift**: Replaced procedural Python logic with a **Service-Oriented Architecture** using Interfaces and Dependency Injection (DI).
* **Robust Data Parsing**: Upgraded string splitting and stripping to **Regular Expressions (Regex)** for stricter and more reliable validation of the `MM/DD(Name)` Notion property format.
* **Type Safety**: Leveraged C#’s strong typing and `Record` types to catch errors during development rather than at runtime.

---

## 📄 License
This project is licensed under the MIT License.