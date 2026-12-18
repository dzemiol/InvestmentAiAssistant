# Investment AI Assistant

An AI-powered investment assistant built with **ASP.NET Core, Blazor and OpenAI**. The application aims to support users in investment-related tasks by combining AI capabilities with a data-driven web interface.

## Overview

Investment AI Assistant is a web application designed to explore the possibilities of integrating Large Language Models into investment-related software.

The project combines a modern .NET backend, an interactive Blazor interface, persistent data storage and OpenAI integration to create an extensible foundation for an AI-powered investment assistant.

## Tech Stack

| Technology | Purpose |
|---|---|
| C# / .NET 10 | Application backend |
| ASP.NET Core | Web application framework |
| Blazor Server | Interactive user interface |
| OpenAI API | AI integration |
| Entity Framework Core | Database access and ORM |
| MySQL | Relational database |
| Pomelo.EntityFrameworkCore.MySql | MySQL provider for EF Core |
| ApexCharts | Data visualization |
| Newtonsoft.Json | JSON serialization and processing |

## Architecture

The project follows a modular structure that separates the application's main responsibilities.

```text
InvestmentAiAssistant/
│
├── Components/     # Blazor components and UI
├── Data/           # Database context and data access
├── Migrations/     # Entity Framework migrations
├── Models/         # Application data models
├── Properties/     # Application configuration
├── Services/       # Business logic and external integrations
├── wwwroot/        # Static assets
│
├── Program.cs      # Application entry point
└── InvestmentAiAssistant.csproj
```

## Configuration

Before running the application, configure the required settings.

Create or update `appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "OpenAI": {
    "ApiKey": "YOUR_OPENAI_API_KEY"
  }
}
```

Configure your MySQL connection string using a secure configuration source, such as .NET User Secrets or environment variables.

**Important:** Never commit API keys, database passwords or other sensitive credentials to source control.

## Getting Started

### Prerequisites

- .NET 10 SDK
- MySQL Server 8.0 or compatible version
- OpenAI API key

### Installation

1. Clone the repository:

```bash
git clone https://github.com/dzemiol/InvestmentAiAssistant.git
```

2. Navigate to the project directory:

```bash
cd InvestmentAiAssistant
```

3. Configure your database connection and OpenAI API key.

4. Restore dependencies:

```bash
dotnet restore
```

5. Apply database migrations if required:

```bash
dotnet ef database update
```

6. Run the application:

```bash
dotnet run
```

The application will be available at the local URL displayed in the terminal.

## Key Technical Aspects

- Integration of OpenAI services into a .NET application.
- Building interactive web interfaces using Blazor Server.
- Database management with Entity Framework Core and MySQL.
- Separation of UI components, data models and application services.
- Integration of charting capabilities for data visualization.
- Configuration of external services and application dependencies.

## Purpose

This project was developed as a practical exploration of combining modern .NET technologies with AI-powered functionality in the financial and investment domain.

It demonstrates practical experience with backend development, database integration, interactive web applications and external AI APIs.

## Disclaimer

This application is intended for educational and experimental purposes. It does not constitute financial or investment advice. AI-generated content should not be treated as a substitute for independent financial research.

## Author

**dzemiol**

[GitHub Repository](https://github.com/dzemiol/InvestmentAiAssistant)
