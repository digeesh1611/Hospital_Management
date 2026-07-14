# CogMedi — Hospital Management System

Overview
--------
CogMedi is an ASP.NET Core MVC sample Hospital Management System (HMS) that demonstrates layered web app patterns: Controllers → Services → Views → static assets. The project includes role-based dashboards (Admin, Doctor, Receptionist, Lab, Pharmacist, Billing) and small, static profile pages used for UI mockups and demos.



Getting started (developer)
---------------------------
1. Prerequisites: Visual Studio 2022/2026 or dotnet SDK, Git.
2. Clone the repo and open the solution: Hospital_Management.slnx
3. Build and run the app from Visual Studio (F5) or use `dotnet run` in the project folder.
4. The app runs on an HTTPS port (shown by Visual Studio). Use that URL to open the site.

Quick links / useful endpoints
-----------------------------
- Auth (existing AuthController login endpoints):
  - /login/admin
  - /login/doctor
  - /login/receptionist
  - /login/lab  (also /login/laboratory)
  - /login/pharmacist (also /login/pharmiacist)
  - /login/billing (also /login/billing-discharge)
- Account redirector (convenience):
  - /account/login?role=admin  (redirects to the correct /login/* route)
- Static role profile preview pages (located under wwwroot/profiles):
  - /profiles/index.html
  - /profiles/admin-profile.html, doctor-profile.html, receptionist-profile.html, lab-profile.html, pharmacist-profile.html, billing-profile.html
- Profiles controller (serves static files via MVC):
  - /userprofile or /userprofile/{role}  (also /settings/userprofile)

UI notes
--------
- A role switcher was added to the main sidebar (Views/Shared/_Sidebar.cshtml). It appears above the Sign Out area and expands using a accessible <details>/<summary> element.
- For static profile pages a CSS checkbox-panel toggle is used; a small script ensures the role panel auto-closes when a role link is clicked.
- Shared profile styles live in: wwwroot/profiles/profile.css

Where to look in the code
-------------------------
- Controllers/ProfilesController.cs — serves static profile HTML from wwwroot/profiles
- Controllers/AccountController.cs — redirects /account/login?role=... to existing auth routes
- Controllers/AuthController.cs — existing login/logout actions and cookie sign-in helper
- Views/Shared/_Sidebar.cshtml — sidebar markup and role switcher
- wwwroot/profiles/* — static profile HTML mockups and role-panel JS/CSS

Development notes
-----------------
- The project uses a demo HospitalService for in-memory data. For production, replace it with EF Core + a persistent DB and proper credential checks.
- Routes and role names are intentionally permissive to demonstrate role-driven UI paths; normalize role naming if integrating with a real identity provider.

Contributing
------------
Fork, create a feature branch, and submit a pull request. For UI changes, keep HTML and CSS in separate files and prefer Razor partials for reuse in the layout.

License
-------
This repository contains demo code. Adjust licensing header as required before publishing.
