# EventEase: Blazor Event Management App

An educational .NET 10 Blazor Web App showcasing event cards, two-way binding, validated registration, navigation, session-scoped state, and attendance tracking.

## Features
- `EventCard.razor`: reusable event display with a live two-way-bound interest slider.
- Searchable event list and details page with parameterized `/events/{id}` routes.
- Registration at `/register/{id}` with `[Required]`, `[EmailAddress]`, and validation messages.
- Capacity checks, duplicate-email checks, and not-found routing fallbacks.
- Session-scoped registration state and per-session attendance tracker.
- Responsive layout and keyboard-focus styling.

## Run
1. Install the .NET 10 SDK.
2. From the project directory run `dotnet restore` then `dotnet run`.
3. Visit the http(s) URL shown in the console.

## Copilot assistance summary
1. **Foundational design:** Microsoft Copilot helped draft the reusable event card, model fields, and two-way-bound interest control.
2. **Routing and debugging:** Copilot helped outline typed route parameters and suggested not-found handling.
3. **Performance and validation:** Copilot assisted with narrowing list filtering, validating forms, checking capacity, and avoiding duplicate registrations.
4. **Advanced features:** Copilot helped structure session state, a validated registration form, and an attendance tracker.
5. **Human review:** The implementation was organized and reviewed for logical consistency. You should build, run and test on your machine before submitting.

## Try these tests
- Search by event name and location; try no-match queries.
- Follow an event detail route and an invalid route such as `/events/999`.
- Register with blank name or invalid email; verify validation appears.
- Submit a legitimate registration and observe it under Attendance.
- Toggle a registered event's attendance and check the count updates.

## Important limitations
This is a learning/demo project. EventStore and SessionState are **scoped to the current Blazor interactive session** and do not use a permanent database or authentication. Registrations won't persist between sessions, and names/emails entered are demo values only. The attendance page is **not** an administrator-grade access-control system; do not deploy it for real attendee data without identity management, database storage, and authorization.

The code was generated with assistance from Microsoft Copilot. No external packages or images are required.

## Coursera rubric map
1. GitHub public repository: upload this full project to GitHub (not done automatically).
2. Event Card: `Components/Shared/EventCard.razor`.
3. Routing: `Components/Routes.razor`, `EventDetails.razor`, `Register.razor`, `Attendance.razor`.
4. Performance and validation: `Home.razor`, `EventStore.cs`, `Registration.cs`.
5. Registration, session, attendance: `Register.razor`, `SessionState.cs`, `Attendance.razor`.
6. Copilot summary: this README.
