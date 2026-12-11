# CampusGear

Campus equipment booking system for PROG30000 Enterprise Application, Sheridan College.

GitHub: https://github.com/kapokris/CampusGear

## Team (Group 6)
- Krishna Kapoor
- Ravneet Kaur Ranu
- Harvard Ha
- Cameron Collins

## What it does
Students register, browse campus equipment (cameras, laptops and so on) and book it. Staff approve bookings, record returns and log maintenance. Admins also see reports.

Users: Student, Staff, Admin.

## Architecture
MVC Client (CampusGear.Web) -> HttpClient -> Web API (CampusGear.Api) -> Service Layer -> EF Core -> SQL Server (LocalDB)

- CampusGear.Web: MVC website and ASP.NET Core Identity login (cookie auth, roles)
- CampusGear.Api: Web API controllers, service layer, EF Core models and migrations
- CampusGear.Web.Tests: MSTest and Moq unit tests (12 tests)

Entities: User, Category, Equipment, Booking, LateFee, MaintenanceRecord.
A User has many Bookings. A Category has many Equipment. Equipment has many Bookings and MaintenanceRecords. A returned late Booking has a LateFee.

## Business rules
- Maximum 3 active bookings per student
- No bookings in the past
- Item must be available, and not under maintenance
- Overlapping bookings are rejected (409 Conflict)
- Unpaid late fees block new bookings
- Late fee is $5 per day
- Only Pending bookings can be approved or edited; only Approved bookings can be returned
- Maintenance can only be logged on available items, and must be completed before it is deleted

## How to run (Windows, Visual Studio)
1. Open CampusGear.slnx in Visual Studio (.NET 10).
2. Package Manager Console: set the default project to CampusGear.Api and run Update-Database.
3. Set multiple startup projects: CampusGear.Api and CampusGear.Web.
4. Press F5.
5. API: https://localhost:7023/swagger  Website: https://localhost:7028

Note: uses SQL Server LocalDB, so it runs on Windows.

## Test logins (password: Campus123!)
- student@campus.ca (Student)
- student2@campus.ca (Student)
- staff@campusgear.com (Staff)
- admin@campusgear.com (Admin)

## Run the tests
Visual Studio: Test Explorer -> Run All. Or: dotnet test

## Contributions
| Member | Features built |
|---|---|
| Krishna Kapoor | Login, roles, student registration, staff dashboard, maintenance and report web pages, unit tests, repo and merging |
| Ravneet Kaur Ranu | Database design and models, maintenance, late fee and report logic |
| Harvard Ha | Web API, service layer, business rules, migrations |
| Cameron Collins | Student MVC pages (equipment list, booking, my bookings) |
