# Final Project Web App

## How to Run

1. Clone or download this repository.
2. Import the project into **Visual Studio 2022 or 2026** (open the `.sln` file).
3. Open the **Package Manager Console** (Tools > NuGet Package Manager > Package Manager Console) and run:
   ```
   Update-Database
   ```
4. Press **F5** (or click Run) to start the site.

## About the Site

Final Project Web App is an ASP.NET Core MVC website built with Entity Framework Core. It is an NFL teams explorer that lets you browse all 32 NFL teams.

**Features**

- **Home page:** an overview of the site with quick links to the Teams page and the About pages.
- **NFL Teams page:** shows every team and lets you filter by conference (AFC or NFC) and by division (North, East, South, West). Teams can also be viewed in detail, added, edited, and deleted.
- **Schedule page:** stores the NFL schedule, listing away team and home team.
- **About Me pages:** hover over the "About Me" tab in the navigation bar on any page to see a dropdown with each team member's name. Each member has their own About page.

The database is seeded with all 32 NFL teams, 2 conferences, and 4 divisions.

## Team Members

- Nolan Earl
- Jack Braun
- Xuhui Zou
