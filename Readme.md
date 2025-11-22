
#  Bongo – Study Room Booking Application

Bongo is a modular ASP.NET Core 8.0 application designed to manage study room bookings.  
It follows a clean architecture approach separating the application into multiple projects for **Core**, **Data Access**, **Models**, **Web**, and **Tests**, ensuring maintainability, scalability, and testability.

---

## 📂 Project Structure
```
src/  
├── Bongo.Core/         # Business logic and service layer  
├── Bongo.DataAccess/   # Database context, repositories (EF Core)  
├── Bongo.Models/       # Domain models, validation attributes, and view models  
├── Bongo.Web/          # ASP.NET Core MVC application (UI Layer)  
tests/  
├── Bongo.Core.Tests/         # NUnit unit tests for Core services  
├── Bongo.DataAccess.Tests/   # NUnit tests for DataAccess repositories (EF InMemory)  
├── Bongo.Models.Tests/       # Model and validation tests  
├── Bongo.Web.Tests/          # Controller and Web-layer tests using Moq
```

---

##  Features

- **Study Room Management:** View and list available study rooms.
- **Room Booking System:** Book study rooms for a specific future date.
- **Validation:** Enforces constraints such as “date must be in the future”.
- **Layered Architecture:**
  - **Models:** Domain entities and validation.
  - **Core:** Business logic and service interfaces.
  - **DataAccess:** Entity Framework Core repositories.
  - **Web:** MVC endpoints and UI presentation.
- **Unit Tested:** Comprehensive coverage using **NUnit** and **Moq**.
- **Entity Framework Core (Code First):** Migrations and seeding included.
- **SQL Server + In-memory database testing support.**

---

##  Technologies Used

| Category | Technology |
|-----------|-------------|
| Framework | .NET 8.0 |
| Backend | ASP.NET Core MVC |
| ORM | Microsoft Entity Framework Core 8 |
| Database | SQL Server |
| Unit Testing | NUnit, Moq |
| Tools | EF Core Tools, EF InMemory Provider |

---

##  Getting Started

### 1. Clone the Repository
```bash
git clone https://github.com/yourusername/bongo.git
cd bongo
```

### 2. Configure the Database

Update  **appsettings.json**  (in  Bongo.Web) to match your SQL Server connection:
  
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=BongoDB;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

### 3. Apply Migrations
Use the Entity Framework CLI to create and seed the database:

bash

```bash
cd src/Bongo.Web
dotnet ef database update
```
### 4. Run the Application

bash

```bash
dotnet run --project src/Bongo.Web/Bongo.Web.csproj
```

Then open your browser at:  [https://localhost:5001](https://localhost:5001/)
## 🧪 Running Tests

All layers have comprehensive unit tests built using  **NUnit**.

Run them all:
```bash
dotnet test
```

You can run individual test projects as well:
```bash
dotnet test tests/Bongo.Core.Tests
dotnet test tests/Bongo.DataAccess.Tests
dotnet test tests/Bongo.Models.Tests
dotnet test tests/Bongo.Web.Tests
```
##  Example Code Snippets

### Booking a Study Room (Service Layer)

```csharp
var result = _studyRoomBookingService.BookStudyRoom(new StudyRoomBooking {
    FirstName = "John",
    LastName = "Doe",
    Email = "john.doe@example.com",
    Date = DateTime.Now.AddDays(3)
});

if (result.Code == StudyRoomBookingCode.Success)
{
    Console.WriteLine($"Room booked successfully! Booking ID: {result.BookingId}");
}
else
{
    Console.WriteLine("No rooms available for the selected date.");
}
```

##  Project Design

-   **Dependency Injection:**  Configured in  Startup.cs.
-   **Repository Pattern:**  Abstracts data persistence behind interfaces.
-   **Service Layer:**  Core business logic independent from UI or database concerns.
-   **Validation Layer:**  Custom DataAnnotations (e.g.,  DateInFutureAttribute).
-   **Testing-First Design:**  Core logic validated via unit and integration tests.
  
----------

> 💡  _Bongo demonstrates clean architecture in ASP.NET Core while maintaining high-quality test coverage and strong separation of concerns._
