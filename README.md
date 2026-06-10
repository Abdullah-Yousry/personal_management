# Personal Productivity & Time-Tracking Web API

A specialized RESTful Backend Web API built using **C#** and **.NET Core** to act as a personal time-tracker and session management system. This project features secure JWT Authentication, role-based authorization, and comprehensive analytical queries to track productivity metrics across customized categories.

---

## 🚀 Technical Stack & Tools

* **Backend Framework:** .NET Core (Web API)
* **Language:** C# (LINQ, Async Processing)
* **Database Engine:** MySQL
* **ORM:** Entity Framework Core (Code-First)
* **Security:** JWT Bearer Authentication & BCrypt Password Hashing

## 📌 Core Features & Architecture

### 1. Secure Authentication & User Identity

* **BCrypt Hashing:** Passwords are cryptographically secured using `BCrypt.Net` before database storage.
* **JWT Bearer Tokens:** State-free authorization using securely signed JSON Web Tokens (containing `UserId`, `Email`, and `Role` claims).
* **Admin Privilege Management:** A dedicated `AdminsController` protected by custom role policies (`AdminsOnly`) to oversee platform statistics and manage user states.

### 2. Advanced Session Lifecycle State-Machine

Tracks real-world time-logs through defined dynamic states (`Pending`, `Running`, `Paused`, `Finished`):

* Calculates exact accumulated productivity minutes via `TimeSpan` structural deltas during the Pause/Run cycle.
* Implements concurrent session locks ensuring a user cannot trigger multiple parallel active sessions.
* Enforces strict business validations on completion (e.g., minimum activity limits, character length caps on task descriptions).

### 3. Isolated Resource Multi-Tenancy

* **Scoped Categories:** Users can organize tasks into separate fields (e.g., CP, Backend, College). New users receive an automatic default "General" category upon registration.
* **Contextual Data Safety:** All data queries (`Categories` & `Sessions`) are deeply filtered at the architecture level using the runtime token's `ClaimTypes.NameIdentifier`.

### 4. Analytical Productivity Dashboards

* **DaySummary:** Groups finished logs on a targeted calendar day by category, providing quick metric sums.
* **SummaryOfDays:** Generates historical performance time-series across an adjustable day-window, executing custom C# object groupings.

---

## 🗂️ Relational Database Layout (Fluent API configuration)

The database constraints are customized through EF Core Fluent API mappings to handle structural lifecycles safely:

* **User ──> Categories / Sessions:** Formed with strict `DeleteBehavior.Restrict` rules on user paths to block accidental operational orphans.
* **Category ──> Sessions:** Arranged with cascade configurations; removing a category automatically clears its tracking logs.

---

## 🛠️ How to Run Locally

1. **Clone the Repository:**
```bash
git clone https://github.com/Abdullah-Yousry/personal_management.git

```


2. **Configure Database Connection:**
Open `appsettings.json` and provide your MySQL connection string under `"DefaultConnection"`.
3. **Apply Database Migrations:**
Ensure your local MySQL server is active, then run:
```bash
dotnet ef database update

```


4. **Run the Application:**
```bash
dotnet run

```


*The Swagger interface will be available dynamically in development mode to test all endpoints (`/swagger/index.html`)*.