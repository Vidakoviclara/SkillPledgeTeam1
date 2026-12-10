# Manual testing

## How to test

From the repository root on Windows, run the app in Development:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --project .\SkillPledgeTeam1
```

The app uses the configured SQL Server LocalDB connection. In Development, startup applies migrations and seeds demo data when the database has no projects, skills, or pledges.

Demo accounts:

| Email | Password |
|---|---|
| alex.morgan@skillpledge.local | Demo!2026 |
| samira.chen@skillpledge.local | Demo!2026 |

To reset the demo data, stop the app and drop its configured database, then start the app again in Development. If `dotnet-ef` is installed, run `dotnet ef database drop --project .\SkillPledgeTeam1 --force` from the repository root; alternatively, drop the configured LocalDB database in SQL Server Object Explorer. On the next launch, migrations and demo data are recreated. Dropping the database also removes any test accounts and changes.

## US1 — Register and log in

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T01 | Open **Register**, enter a new unique email and a valid password and confirmation, then submit. | Registration succeeds; the new account can access authenticated pages. |  |  |
| T02 | Log out if needed, open **Login**, and sign in as `alex.morgan@skillpledge.local` with `Demo!2026`. | Login succeeds and the signed-in account is shown in the navigation. |  |  |
| T03 | Submit the registration form with required fields empty. | Validation errors are shown and no account is created. |  |  |
| T04 | Attempt to register using an existing demo email, then try logging in with a wrong password. | Registration is rejected for the existing account; invalid credentials do not sign in. |  |  |

## US2 — Post a project

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T05 | Sign in as Alex, open **Projects** → **Post a project**, enter a title, description, future deadline, and at least one skill, then post. | The project is created as Open and its details page shows the submitted information and skills. |  |  |
| T06 | Leave the title or description empty and submit a project. | The form shows validation errors and the project is not created. |  |  |
| T07 | Enter today or an earlier date as the deadline and submit. | The form reports that the deadline must be in the future; the project is not created. |  |  |
| T08 | Leave all skills unselected and submit. | The form asks for at least one skill; the project is not created. |  |  |
| T09 | Open **Post a project**, then select **Cancel**. | The form closes without creating a project. |  |  |
| T10 | While logged out, open `/Projects/Create`. | The request is redirected to authentication; no project is created. |  |  |

## US3 — Browse open projects

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T11 | Open **Projects** while logged in or logged out. | Open projects are listed with their owner, deadline, status, skills, and details link; In progress and Completed projects are not listed. |  |  |
| T12 | Search for text that is not present in any open project, then select **Clear**. | The search shows “No projects found”; Clear restores the open-project list. |  |  |
| T13 | Open `/Projects/Details/999999` (or another ID that does not exist). | The app returns Not Found and does not display another project. |  |  |

## US4 — Edit or delete my project

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T14 | Sign in as a project owner, open one of your projects, choose **Edit**, change its title or status, and save. | The details page shows the saved changes. |  |  |
| T15 | On your project details page, choose **Delete**, confirm deletion, and return to **Projects**. | The project is deleted and no longer appears in the project list. |  |  |
| T16 | Sign in as Samira and open Alex’s project Edit or Delete URL directly. | The request is forbidden and the project remains unchanged. |  |  |
| T17 | Open an Edit or Delete URL with a nonexistent project ID. | The app returns Not Found and no data changes. |  |  |
| T18 | Edit your project with an empty title or description, or change its deadline to today or an earlier date, then save. | Validation errors are shown and the project retains its previous values. |  |  |
| T19 | Open your project’s Delete page and choose **Cancel**; separately, open Edit and choose **Cancel**. | The project is not deleted and unsaved edits are discarded. |  |  |
| T20 | While logged out, open a project Edit or Delete URL. | The request is redirected to authentication; no project changes. |  |  |

## US5 — Offer knowledge (pledge)

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T21 | Sign in as Samira, open Alex’s **Accessible Campus Map**, choose **Offer**, select an uncovered required skill, enter 5 hours, and submit. | The pledge is saved and appears on the project details page with its skill and hours. |  |  |
| T22 | Submit a pledge with 0 hours, then try again with 201 hours. | Each submission is rejected with the 1–200 hour validation; no invalid pledge is saved. |  |  |
| T23 | Submit the pledge form without selecting a skill. | Validation prevents the pledge from being saved. |  |  |
| T24 | Try to pledge to your own project, or submit a second pledge for a skill already covered on that project. | The app rejects the pledge and does not add another pledge. |  |  |
| T25 | As Samira, open the pledge form URL for **Language Exchange Connect** (In progress). | The app reports that the project is not open for pledges and does not show a submission form. |  |  |
| T26 | On a pledge you made, choose **Withdraw** and cancel the browser confirmation. | The pledge remains on the project and in your dashboard. |  |  |
| T27 | While logged out, open a pledge form for an open project. | The request is redirected to authentication; no pledge is created. |  |  |

## US6 — Skills covered progress

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T28 | Open **Campus Food Rescue Network** details. | The progress shows 1 of 3 skills covered; Marketing is marked covered and the other required skills are not. |  |  |
| T29 | Open **Language Exchange Connect** details, which has no seeded pledges. | Progress shows 0 of 3 skills covered and no required skill is marked covered. |  |  |
| T30 | On **Campus Food Rescue Network**, try to pledge the already-covered Marketing skill again. | The duplicate pledge is rejected and the displayed coverage remains 1 of 3. |  |  |
| T31 | As Samira, pledge each of the two remaining required skills to **Campus Food Rescue Network**, then reload its details. | Progress shows 3 of 3 skills covered and all required skills are marked covered. |  |  |

## US7 — Search by skill

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T32 | On **Projects**, choose **Web development** under **Skill needed** and filter. | Only open projects requiring Web development are listed. |  |  |
| T33 | Select a skill that no open project requires, then filter. | The list shows “No projects found.” |  |  |
| T34 | Combine a skill filter with search text that matches no project, then choose **Clear**. | The combined filters show no results; Clear removes the filters and restores the open-project list. |  |  |

## US8 — My projects and pledges

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T35 | Sign in as Alex and open **My SkillPledge**. | The dashboard shows Alex’s projects, pledges, pledge hours, and corresponding counts; it does not include Samira’s records. |  |  |
| T36 | While logged out, open `/Dashboard/Index`. | The request is redirected to authentication. |  |  |
| T37 | Register and sign in as a new account that has no projects or pledges, then open **My SkillPledge**. | Counts and offered hours are zero, with the empty-state messages for projects and pledges. |  |  |
| T38 | Sign in as Samira and open **My SkillPledge**. | The dashboard shows Samira’s own projects and pledges, not Alex’s; counts and hours match the displayed pledges. |  |  |

## Gaps and limits

- The repository README lists US1–US8 by title, but contains no detailed acceptance criteria for those stories. The tests above therefore cover only behavior present in the app.
- Registration and login use ASP.NET Core Identity’s default UI; the repository config disables required account confirmation, but contains no custom registration/login acceptance criteria or custom account pages.
- Skills-covered progress is implemented as a count and percentage of required skills covered by pledges. No hours-based progress criterion or metric was found.
- Expired-project pledge rejection exists in the project rules, but the seeded projects all have future deadlines and the project form rejects past deadlines. There is no browser-created fixture for that case without changing data outside this manual test plan.
