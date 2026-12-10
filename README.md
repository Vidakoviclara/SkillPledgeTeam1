# SkillPledge

## Idea

Students post projects that need skills, and students from other fields back these projects with their knowledge and time instead of money. The product goal is to connect student projects with the knowledge and time they need to succeed.

## Team

| Name | University | Study field | Role (Product owner, Developer, UX & design, Business & pitch) |
|---|---|---|---|
| Lara Vidaković | EFOS – Faculty of Economics and Business in Osijek | Business informatics | Team lead |
| Amke De Vroede | UCLL – UC Leuven-Limburg | Business management finances and insurance | Product owner |
| Kevin Hummel | Hochschule der Medien Stuttgart | Industrial engineering  | Developer |
| Ayyub Baroudi | Hochschule der Medien Stuttgart | Industrial engineering  | Business & pitch |
| Gabriela Sawicka | Bialystok University of Technology | Management | UX |
| Ruxandra Cocoș | Bucharest University of Economic Studies | Management informatics sistems | Developer |

Scrum Master (all teams): Ena Matanović, EFOS

## Backlog

| User story | MoSCoW | Sprint |
|---|---|---|
| US1 Register and log in | Must | S1 |
| US2 Post a project | Must | S2 |
| US3 Browse open projects | Must | S1 |
| US4 Edit or delete my project | Must | S2 |
| US5 Offer knowledge – pledge | Should | S2 |
| US6 Skills covered progress | Should | S2 |
| US7 Search by skill | Could | S3 |
| US8 My projects and pledges | Could | S3 |

Won't have this time: money payments, chat, mobile app, ratings.

## Features

The following US1–US8 features are implemented in the app; no wireframe-only versions were identified.

| User story | What works |
|---|---|
| US1 Register and log in | Students can register and log in using ASP.NET Core Identity. |
| US2 Post a project | Signed-in students can post projects with a description, future deadline and required skills. |
| US3 Browse open projects | Anyone can browse open projects, search titles and descriptions, and sort by newest, deadline or pledge count. |
| US4 Edit or delete my project | Project owners can edit or delete their own projects. |
| US5 Offer knowledge – pledge | Signed-in students can pledge a needed skill and 1–200 hours to another student's open project, and withdraw their own pledges. |
| US6 Skills covered progress | Project cards and details show the number and percentage of required skills covered by pledges. |
| US7 Search by skill | Project browsing can be filtered by a required skill and combined with text search. |
| US8 My projects and pledges | The signed-in dashboard lists a student's projects and pledges, counts, and total hours offered. |

## Screens

- Home: `/`
- Register: `/Identity/Account/Register`
- Log in: `/Identity/Account/Login`
- Browse and search projects: `/Projects`
- Project details: `/Projects/Details/{id}`
- Post a project: `/Projects/Create`
- Edit or delete a project: `/Projects/Edit/{id}` and `/Projects/Delete/{id}`
- Offer knowledge: `/Pledges/Create?projectId={id}`
- My SkillPledge dashboard: `/Dashboard/Index`

## Tech stack

- C# and ASP.NET Core MVC with Razor Pages on .NET 10
- Entity Framework Core with SQL Server
- ASP.NET Core Identity; account confirmation is not required
- Bootstrap 5
- LocalDB on Windows; SQL Server in Docker on Mac

## How to run

### Windows

Install the .NET 10 SDK and SQL Server LocalDB. Open `SkillPledgeTeam1.slnx` in Visual Studio, set `SkillPledgeTeam1` as the startup project, and press **F5**. The launch profiles use Development; on first startup the app applies migrations and seeds demo data.

### Mac

Install the .NET 10 SDK and Docker, then start a SQL Server container. This repository has no checked-in Dockerfile or Compose configuration. Store the database connection string in .NET user secrets (replace `[PASSWORD]` with the password you set for the container), then run the app:

```sh
docker run --name skillpledge-sql -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD='[PASSWORD]' -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=SkillPledgeTeam1;User Id=sa;Password=[PASSWORD];TrustServerCertificate=True" --project ./SkillPledgeTeam1
dotnet run --project ./SkillPledgeTeam1
```

Run in Development to apply migrations and seed the demo data. The demo accounts from `SkillPledgeTeam1/Data/DbSeeder.cs` are:

| Email | Password |
|---|---|
| alex.morgan@skillpledge.local | [PASSWORD] |
| samira.chen@skillpledge.local | [PASSWORD] |

The demo password is redacted here.

## Testing

See [TESTING.md](TESTING.md) for the manual test cases for US1–US8.

## Where we used AI

-

Every change was reviewed by a team member.

## What we would build next

Three ideas from our Won't have list:

- Money payments
- Chat
- Mobile app
