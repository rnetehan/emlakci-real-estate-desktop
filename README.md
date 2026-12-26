# Acar Real Estate — Desktop Management System

A full-featured **C# Windows Forms (.NET Framework 4.8) & SQLite** desktop application built for real estate agencies (*Acar Gayrimenkul*) to manage property listings, districts/neighborhoods, photo galleries, and database backups.

---

## Key Features

- **Role-Based Access Control:** Separate **Admin** and **User** portals (AdminForm & UserForm) with SQLite-backed user authentication.
- **Complete Property CRUD:** Add, edit, view, and delete apartment listings with detailed attributes:
  - Sale/Rent type (AramaTipi), Price, Net/Gross m², Room Count, Floor, District & Neighborhood
  - Rich amenity flags: Furnished, Installment-eligible, Elevator, Parking, Balcony, Storage, Garden, Mortgage-eligible
- **Multi-Image Gallery:** Store and manage multiple property images per listing (ApartmentImages table) with detail preview (ApartmentDetailForm).
- **Transactional SQLite Data Layer:** Clean separation into Data/, Models/, Services/, and Forms/ with automatic schema initialization and backward-compatible column migrations.
- **Database Backup Service & Smoke Tests:** Includes DatabaseBackupService and PowerShell smoke tests (	ests/DatabaseBackupSmokeTests.ps1).

## Project Structure

`	ext
├── Data/           # SQLite connection, schema init & seed data
├── Forms/          # WinForms UI (Login, Admin, User, Detail & Edit dialogs)
├── Models/         # Apartment & ComboItem domain models
├── Services/       # ApartmentService, DistrictService, DatabaseBackupService
├── Properties/     # Assembly metadata & app resources
├── tests/          # PowerShell smoke tests for DB backup service
└── emlakci.csproj  # .NET Framework 4.8 WinForms project file
`

## Tech Stack
- **Language:** C# (.NET Framework 4.8)
- **UI:** Windows Forms (WinForms)
- **Database:** SQLite (System.Data.SQLite)

## Getting Started
1. Open emlakci.slnx (or emlakci.csproj) in **Visual Studio**.
2. Restore NuGet packages (System.Data.SQLite).
3. Build and run (F5). The SQLite database (emlak.db) and seed data are initialized automatically on first launch.

---

### Türkçe
**Acar Gayrimenkul** için C# WinForms ve SQLite ile geliştirilmiş masaüstü emlak yönetim uygulamasıdır. Yönetici/kullanıcı panelleri, çoklu fotoğraf galerisi, gelişmiş özellik filtreleme, ilçe/mahalle yönetimi ve veritabanı yedekleme özelliklerini içerir.