# 🏙️ Smart City Management Simulation

**A fully object-oriented C# simulation project** that models a smart city's infrastructure —  
covering electricity, water, traffic, and emergency systems.  
Built with professional architecture, SOLID principles, and layered design.

---

## 🚀 Overview

The **Smart City Management Simulation** is a console-based system that demonstrates  
how autonomous city systems interact through **events**, **delegates**, and **sensors**.  
It simulates real-time anomaly detection (like traffic congestion or water leaks)  
and dynamically dispatches vehicles while generating and saving performance reports.

---

## 🧠 Core Features

### ⚙️ Architecture

- **Multi-layered Clean Architecture**
  - `Core` → Entities, Enums, Interfaces, Events
  - `Logic` → Controllers, Simulation Engine, Analytics
  - `Data` → Repositories & JSON Persistence
  - `UI` → Interactive Console Menu & Dashboard
- **SOLID Principles Applied** across all services and controllers.
- **Fully Object-Oriented Design** (Encapsulation, Inheritance, Abstraction, Polymorphism).

### 🛰️ Simulation Engine

- Dynamic generation of:
  - Districts (Downtown, North, South, East, West)
  - Services (Electricity, Water, Traffic, Emergency)
  - Vehicles (Maintenance, FireTruck, Police, Ambulance)
- Each service owns multiple **Sensors<T>** that trigger **real-time alerts**  
  when thresholds are exceeded.

### 🔔 Events & Delegates

- Services (like TrafficService, WaterService, etc.) implement `IAlertable`.
- When a sensor detects an anomaly:
  - A **custom event** (`AlertRaised`) is fired.
  - The **ServiceController** catches it and dispatches the right vehicle.
  - A **Report** is generated and persisted to disk.

### 📊 Analytics & Dashboard

- Average, Fastest, and Slowest Response Times per district.
- Total Alerts grouped by District and Service Type.
- Smart LINQ queries for on-the-fly analysis.
- Interactive filtering in the console:
  - Filter by District
  - Filter by Service Type
  - Filter by Status

### 🧩 Data Persistence

- Reports are saved in structured JSON:
- Clean serialization using `System.Text.Json`
- Case-insensitive, field-inclusive deserialization.

### 🧰 Logging

- Custom `ILogger` abstraction
- `ConsoleLogger` implementation with color-coded output:
- 🔵 INFO
- 🟡 WARN
- 🔴 ERROR
- 🟣 DATA

### 🧪 Testing (SmartCity.Tests)

- Unit tests cover:
- Sensor threshold logic
- Alert generation
- Report creation and persistence
- Simulation integrity and analytics accuracy.

---

## 🏗️ Tech Stack

| Layer        | Technology / Concepts                     |
| ------------ | ----------------------------------------- |
| Language     | C# (.NET 8)                               |
| Paradigm     | OOP, SOLID                                |
| Data Storage | JSON (System.Text.Json)                   |
| Patterns     | Observer (Events), Repository, Controller |
| Libraries    | LINQ, Collections, Generics               |
| Logging      | Custom Console Logger                     |
| Testing      | xUnit / NUnit Ready                       |
| Future Ready | WPF / Blazor Dashboard Integration        |

---

## 🧩 Project Structure

```
SmartCitySimulationSolution/
│
├── SmartCity.Core/
│   ├── Entities/
│   │   ├── City.cs
│   │   ├── District.cs
│   │   ├── Report.cs
│   │   └── Sensor.cs
│   ├── Enums/
│   │   └── ServiceType.cs, VehicleType.cs
│   ├── Interfaces/
│   │   ├── IAlertable.cs
│   │   ├── IReportable.cs
│   │   └── ILogger.cs
│   ├── Events/
│   │   └── AlertEventArgs.cs
│   └── Services/
│       ├── Service.cs (abstract)
│       ├── ElectricityService.cs
│       ├── WaterService.cs
│       ├── TrafficService.cs
│       └── EmergencyService.cs
│
├── SmartCity.Data/
│   ├── DataContext/
│   │   └── CityContext.cs
│   ├── Persistence/
│   │   └── JsonStorage.cs
│   └── Repositories/
│       └── GenericRepository.cs
│
├── SmartCity.Logic/
│   ├── Controllers/
│   │   ├── ServiceController.cs
│   │   ├── VehicleController.cs
│   │   └── AnalyticsEngine.cs
│   ├── Simulation/
│   │   └── SimulationEngine.cs
│   └── Logging/
│       └── ConsoleLogger.cs
│
├── SmartCity.UI/
│   ├── Menu/
│   │   └── MainMenu.cs
│   ├── Display/
│   │   └── Dashboard.cs
│   └── Program.cs
│
└── SmartCity.Tests/
    └── Unit Tests for Sensors, Alerts, Reports, and Analytics
```
