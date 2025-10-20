# ⚙️ AutoInsight Dashboard API (In-Memory .NET 9 Version)

This is a lightweight **.NET 9 Web API** for the **AutoInsight Dashboard project**, designed for frontend integration and candidate practical tests.  

It provides RESTful endpoints for managing **Dashboards** and **Widgets**, stored in **in-memory lists** (no SQL Server required).  

---

## 🚀 Features

- Built with **.NET 9 (ASP.NET Core Web API)**
- Uses **in-memory data storage** (no DB setup)
- Provides CRUD endpoints for Dashboards
- **CORS enabled** for React frontend (`http://localhost:5001`)
- **Swagger UI** for API testing
- Quick setup — run in under 2 minutes!

---

## 🧩 Tech Stack

| Component | Framework / Library | Description |
|------------|----------------------|--------------|
| Backend | .NET 9 | Web API hosting |
| API Docs | Swashbuckle.AspNetCore | Swagger UI |
| Data | In-memory repository | Simulates a database |
| Auth | None (for simplicity) | Open access for frontend |
| UI Consumer | React + Shadcn UI | Frontend connects to this API |

---

## 🛠️ Requirements

Before running, make sure you have:

| Tool | Version | Download |
|------|----------|-----------|
| **.NET SDK** | 9.0+ | [Download .NET 9 SDK](https://dotnet.microsoft.com/download) |
| **Visual Studio 2022** *(or newer)* | with ASP.NET workload | [Download VS 2022](https://visualstudio.microsoft.com/vs/) |
| **or Visual Studio Code** | with C# Dev Kit | [Download VS Code](https://code.visualstudio.com/) |

---

## ⚙️ Setup Instructions

### 1️⃣ Clone or Download the Project

```bash
git clone https://github.com/menakeobhasha/DashboardPractical.git
cd AutoInsight.DashboardAPI
