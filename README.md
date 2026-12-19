\# Internship and Training Opportunities Portal



A full-stack web portal that connects university students with internship and training opportunities, and gives administrators full control over opportunities, companies and applications.



Built as a team final project (Project #22) with \*\*Angular\*\*, \*\*ASP.NET Core Web API\*\* and \*\*Oracle Database\*\*.



\## Repository structure



| Folder | Contents |

|---|---|

| \[`frontend/`](frontend) | Angular + TypeScript single-page application |

| \[`backend/`](backend) | ASP.NET Core 8 Web API (layered: Core, Infrastructure, API) |



\## Architecture



```

Angular (TypeScript)  --REST / JSON-->  ASP.NET Core Web API (C#)  --SQL / PL-SQL-->  Oracle Database

```



\- \*\*Frontend:\*\* Angular and TypeScript

\- \*\*Backend:\*\* ASP.NET Core Web API, Dapper, Repository pattern, Dependency Injection

\- \*\*Database:\*\* Oracle, with PL/SQL stored procedures and packages called from the API

\- \*\*Security:\*\* JWT authentication, role-based authorization, BCrypt password hashing



\## Features



\### Student

\- Register and log in (role-based redirect)

\- Browse, search and filter opportunities by type, location and field

\- View opportunity details: description, required skills and deadline

\- Apply with a cover letter (one application per opportunity)

\- Manage a profile: personal and academic info, skills, experience and CV upload

\- Track application status in \*\*My Applications\*\*



\### Administrator

\- Dashboard with totals: opportunities, registered students, submitted applications, open opportunities

\- Manage opportunities: add, edit, publish, close, delete

\- Manage companies, categories and opportunity types

\- Review applications and update their status: \*Submitted > Under Review > Accepted / Rejected\*

\- View registered student profiles



\### Rules and security

\- Form validation (required fields, email format)

\- Unique email: duplicate registrations are rejected

\- Students cannot apply twice to the same opportunity

\- Expired or closed opportunities cannot be applied to

\- Role-based access: students and administrators have different permissions

\- Protected pages: unauthorized users cannot open them



\## Database



The Oracle schema has \*\*11 tables\*\*: users, student profiles, student skills, student experiences, companies, categories, opportunity types, opportunities, opportunity skills, applications and application statuses.



\## Getting started



\*\*Prerequisites:\*\* .NET 8 SDK, Node.js with npm, and an Oracle database (for example Oracle XE) with the project schema installed.



\### Backend

1\. Create `backend/Final\_project/appsettings.Development.json` (git-ignored) with your own values:

&#x20;  ```json

&#x20;  {

&#x20;    "ConnectionStrings": {

&#x20;      "DBConnectionString": "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))(CONNECT\_DATA=(SERVER=DEDICATED)(SERVICE\_NAME=XEPDB1)));User Id=YOUR\_USER;Password=YOUR\_PASSWORD;"

&#x20;    },

&#x20;    "Jwt": {

&#x20;      "Issuer": "FinalProjectAPI",

&#x20;      "Audience": "FinalProjectUsers",

&#x20;      "Key": "a-long-random-secret-of-at-least-32-characters"

&#x20;    }

&#x20;  }

&#x20;  ```

2\. Run the API:

&#x20;  ```bash

&#x20;  cd backend/Final\_project

&#x20;  dotnet run --launch-profile http

&#x20;  ```

3\. Swagger UI: `http://localhost:5175/swagger`



\### Frontend

```bash

cd frontend

npm install

npm start

```

The app runs on `http://localhost:4200` and calls the API at `http://localhost:5175`.



\## Team



\- Nancy Al-Sheikh Deeb

\- Eyad Bdeir

\- Omar Musleh

\- Rahaf Abu Eyada

\- Fatima

