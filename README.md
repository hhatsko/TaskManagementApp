# Task Management App - AI-Generated Project

## Overview

A Trello-like task and project management board built with .NET 8, GraphQL, React, and TypeScript. This application was developed as part of an AI tools course with 90%+ of the code generated using GitHub Copilot.

### Tech Stack (All Free)

**Backend:**

- .NET 8 Web API
- Entity Framework Core (Database First)
- HotChocolate GraphQL Server
- SQL Server Express/LocalDB
- ASP.NET Core Identity

**Frontend:**

- React 18 + TypeScript
- Apollo Client (GraphQL)
- React Router v6
- Tailwind CSS
- Vite

---

## Architecture Overview

### Project Structure

```
TaskManagementApp/
├── backend/
│   ├── TaskManagement.API/          # Web API & GraphQL endpoint
│   ├── TaskManagement.Domain/       # Domain models, interfaces
│   ├── TaskManagement.Infrastructure/ # EF Core, repositories
│   └── TaskManagement.sln
├── frontend/
│   ├── src/
│   │   ├── components/              # React components
│   │   ├── pages/                   # Page components
│   │   ├── layouts/                 # Layout components
│   │   ├── graphql/                 # GraphQL queries/mutations
│   │   └── utils/                   # Utilities
│   └── package.json
├── database/
│   └── scripts/                     # SQL schema scripts
└── README.md
```

### Architecture Layers

1. **Presentation Layer** (React SPA)
   - Public pages (landing, login, register)
   - User dashboard (task board with Kanban view)
   - Admin panel (user management, analytics)

2. **API Layer** (.NET Web API + GraphQL)
   - GraphQL schema (queries, mutations, subscriptions)
   - Authentication & authorization
   - Business logic validation

3. **Data Access Layer** (EF Core)
   - Database-first approach
   - Repository pattern
   - Unit of Work pattern

4. **Database Layer** (MSSQL)
   - Normalized relational schema
   - Indexes for performance
   - Audit trail tables

---

## Business Logic Overview

### Core Entities

**1. Users**

- Properties: Id, Email, PasswordHash, FirstName, LastName, Role (User/Admin), CreatedAt
- Authentication via JWT tokens
- Role-based authorization

**2. Projects**

- Properties: Id, Name, Description, OwnerId, CreatedAt, UpdatedAt
- Ownership: Each project belongs to a user
- Authorization: Users can only access their own projects (admins can access all)

**3. Tasks**

- Properties: Id, Title, Description, ProjectId, Status, Priority, AssignedToId, DueDate, CreatedAt, UpdatedAt
- Status: Todo → InProgress → Done (workflow enforcement)
- Priority: Low, Medium, High, Critical
- Assignment: Tasks can be assigned to users

**4. Comments**

- Properties: Id, TaskId, UserId, Content, CreatedAt
- Threaded discussions on tasks
- Immutable (no editing, only deletion by owner/admin)

**5. ActivityLogs**

- Properties: Id, EntityType, EntityId, Action, UserId, Changes (JSON), CreatedAt
- Audit trail for all entity changes
- Append-only (immutable)

### Business Rules

1. **Authorization**
   - Regular users can only CRUD their own projects and tasks
   - Admins have full access to all entities
   - Users can comment on tasks they have access to

2. **Task Workflow**
   - Tasks must follow status progression: Todo → InProgress → Done
   - Cannot skip statuses or go backwards (except admins)
   - Status changes are logged in ActivityLogs

3. **Project Ownership**
   - Projects are owned by the creating user
   - Deleting a project cascades to delete all tasks and comments
   - Project transfer is admin-only operation

4. **Task Assignment**
   - Tasks can be assigned to any user (not restricted to project owner)
   - Assigned users get notification (future feature)
   - Unassigned tasks are still accessible by project owner

5. **Data Integrity**
   - All foreign keys enforced with cascading deletes
   - Required fields validated at API level
   - Timestamps auto-managed by database triggers

---

## Prompt & Workflow Log

### Phase 1: Project Setup

**Prompt 1: Initial Planning**

```
"I need to build a full-stack project for an AI tools course. Requirements:
- Must be 90%+ AI-generated code
- Tech stack: .NET 8 Web API, MSSQL (database-first), EF Core, GraphQL (HotChocolate)
- Frontend: React + TypeScript, Apollo Client, React Router
- Must have multiple pages, routing, different layouts (main + admin)
- Suggest 5 project ideas"
```

**Result:** AI suggested 5 projects (LMS, Task Board, E-commerce, Blog, Recipe Manager)
**Accepted:** Task & Project Management Board (Trello-like)
**Changed:** None

**Prompt 2: Backend Structure**

```
"Create a .NET solution with clean architecture:
- TaskManagement.API (GraphQL endpoint)
- TaskManagement.Domain (entities, interfaces)
- TaskManagement.Infrastructure (EF Core, DbContext)
Use database-first approach with MSSQL LocalDB."
```

**Result:** Generated .sln file + 3 projects with proper references
**Accepted:** All - proper separation of concerns
**Changed:** None

**Prompt 3: Database Schema**

```
"Create SQL scripts for:
1. Database creation (TaskManagementDB)
2. Tables: Users, Projects, Tasks, Comments, ActivityLogs
3. Sample data (3 users, 3 projects, 5 tasks)
Include proper relationships, indexes, and constraints."
```

**Result:** 3 SQL files (01_CreateDatabase, 02_CreateTables, 03_SeedData)
**Accepted:** Most of structure
**Changed:** Fixed cascade delete conflict (Tasks.AssignedToId → NO ACTION)

**Prompt 4: EF Core Scaffolding**

```
"Scaffold EF Core models from existing database using:
dotnet ef dbcontext scaffold "Server=(localdb)\mssqllocaldb;Database=TaskManagementDB;Trusted_Connection=true;" \
Microsoft.EntityFrameworkCore.SqlServer -o Models --context-dir . --force"
```

**Result:** Generated DbContext + 5 entity models with navigation properties
**Accepted:** All models
**Changed:** Moved connection string to appsettings.json (from hardcoded)

### Phase 2: GraphQL API

**Prompt 5: GraphQL Queries**

```
"Create HotChocolate GraphQL queries for all entities:
- GetUsers, GetProjects, GetTasks (with optional filters)
- Include projections, filtering, sorting
- Use UsePaging for large datasets"
```

**Result:** Query.cs with all read operations
**Accepted:** All queries
**Changed:** Fixed namespace conflict (Infrastructure.Models.Task vs System.Threading.Tasks.Task)

**Prompt 6: GraphQL Mutations**

```
"Create mutations for:
- CreateProject, UpdateProject, DeleteProject
- CreateTask, UpdateTask, DeleteTask (with activity logging)
- AddComment, DeleteComment
Include business logic for activity logs."
```

**Result:** Mutation.cs with all CRUD operations + auto-logging
**Accepted:** All mutations
**Changed:** None

### Phase 3: Frontend Setup

**Prompt 7: React App**

```
"Initialize Vite React TypeScript app with:
- Apollo Client for GraphQL
- React Router for routing
- Tailwind CSS for styling
- Two layouts: MainLayout (public), DashboardLayout (user area)"
```

**Result:** Vite project + package.json with all dependencies
**Accepted:** All
**Changed:** None

**Prompt 8: Apollo Client Configuration**

```
"Configure Apollo Client to connect to http://localhost:5113/graphql
with InMemoryCache and cache-and-network fetch policy."
```

**Result:** apolloClient.ts with HttpLink
**Accepted:** All
**Changed:** None

**Prompt 9: GraphQL Operations (Frontend)**

```
"Create TypeScript files with GraphQL queries and mutations:
- queries.ts: GET_USERS, GET_PROJECTS, GET_TASKS, GET_TASK
- mutations.ts: CREATE_PROJECT, UPDATE_PROJECT, DELETE_PROJECT, etc.
Include all necessary fields and relationships."
```

**Result:** Complete query/mutation definitions with proper typing
**Accepted:** All
**Changed:** None

**Prompt 10: Pages and Layouts**

```
"Create:
- HomePage (landing page with hero section)
- ProjectsPage (grid of project cards using GET_PROJECTS)
- TasksPage (table view of tasks)
- MainLayout (top nav with Home/Dashboard/Login links)
- DashboardLayout (sidebar with Projects/Tasks/Activity links)"
```

**Result:** All 5 components with Tailwind styling
**Accepted:** All
**Changed:** None

### Phase 4: Troubleshooting

**Prompt 11: Fix Tailwind CSS v4**

```
"Error: PostCSS plugin tailwindcss has moved to @tailwindcss/postcss.
Fix Tailwind CSS v4 compatibility."
```

**Result:** Updated postcss.config.js to use '@tailwindcss/postcss'
**Accepted:** Fix
**Changed:** Also updated index.css to use @import instead of @tailwind directives

**Prompt 12: Fix Apollo Client**

```
"Error: Module '@apollo/client' has no exported member 'useQuery'.
Resolve TypeScript and runtime errors."
```

**Result:** Installed rxjs peer dependency, downgraded to Apollo Client v3.8.10
**Accepted:** Apollo v3 with --legacy-peer-deps
**Changed:** None

---

## Tools & Models Used

1. **GitHub Copilot** (VS Code Extension)
   - Model: Claude Sonnet 4.5
   - Used for: Code generation, architectural decisions, troubleshooting
   - ~90% of code generated via chat prompts
   - Inline suggestions for boilerplate (imports, type definitions)

2. **VS Code** (Free IDE)
   - Primary development environment
   - Extensions: C# Dev Kit, ESLint, Prettier, Tailwind CSS IntelliSense
   - Integrated terminal for all commands

3. **SQL Server LocalDB** (Free, included with Visual Studio)
   - Connection: `(localdb)\mssqllocaldb`
   - Database: TaskManagementDB
   - Managed via sqlcmd CLI

4. **.NET 8 SDK** (Free)
   - Backend runtime and tools
   - dotnet CLI for build/run/ef commands

5. **Node.js 18+** (Free)
   - Frontend runtime
   - npm for package management

6. **Vite 7.3.1** (Free Build Tool)
   - Development server with HMR
   - Fast cold starts (~391ms)

**No MCP servers used** - all work done with built-in Copilot chat

---

## Development Progress

### ✅ Completed (Phase 1 - ~30%)

- [x] Project structure created (backend/frontend/database folders)
- [x] Database schema designed and seeded (5 tables, sample data)
- [x] EF Core models scaffolded (database-first with navigation properties)
- [x] GraphQL API implemented (queries + mutations for all entities)
- [x] React frontend initialized with Vite + TypeScript
- [x] Apollo Client configured and integrated
- [x] Basic routing (3 routes: /, /dashboard, /dashboard/tasks)
- [x] Two basic layouts (MainLayout for public, DashboardLayout for logged-in)
- [x] Projects list page (grid showing 3 projects from DB)
- [x] Tasks table view (showing 5 tasks with status/priority)

### ❌ Critical Missing Features (Phase 2 - Required)

**Must implement for course requirements:**

- [ ] **Third layout** - AdminLayout (requirement: "a few different layouts")
  - Current: MainLayout (visitor), DashboardLayout (user)
  - Missing: AdminLayout (admin-specific navigation and pages)

- [ ] **Authentication & Authorization** (Login/Register/Logout)
  - JWT token implementation in backend
  - Login page with form
  - Register page with validation
  - AuthContext for user state
  - Protected routes
  - Logout functionality

- [ ] **Role-Based Access Control** (Visitor / User / Admin)
  - Visitor: Only sees public pages (home, login, register)
  - User: Sees only their own projects/tasks in DashboardLayout
  - Admin: Sees all data in AdminLayout with user management
  - Backend authorization filters (users see own data, admins see all)

- [ ] **Kanban Board View** (Drag-drop columns: Todo → InProgress → Done)
  - Replace task table with board
  - Drag-drop functionality (@dnd-kit)
  - Visual columns for each status
  - Update status on drop

- [ ] **Task & Project CRUD** (Create/Edit/Delete via modals)
  - CreateProjectModal (working "New Project" button)
  - CreateTaskModal
  - EditTaskModal
  - Delete confirmations
  - Form validation

- [ ] **Admin User Management**
  - UsersManagementPage (list all users)
  - Create new user (admin only)
  - Edit user (change role, reset password)
  - Delete user with confirmation
  - Admin can manage all projects/tasks

- [ ] **Error Handling** (No blank pages, no stack traces)
  - 404 NotFound page
  - ErrorBoundary component
  - User-friendly error messages
  - Loading states

- [ ] **Working Links** (All navigation functional)
  - /login → LoginPage (currently 404)
  - /register → RegisterPage (currently 404)
  - /dashboard/projects/:id → ProjectDetailPage (currently 404)
  - /dashboard/activity → ActivityPage (currently 404)
  - /admin/\* → Admin panel routes (currently don't exist)

### 🎯 Optional Enhancements (After Phase 2)

- [ ] Real-time updates (GraphQL subscriptions)
- [ ] Task filtering and search
- [ ] File attachments
- [ ] Notifications
- [ ] Unit/integration testing

---

## Insights & Learnings

### What Worked Well ✅

1. **Incremental Prompting**
   - Breaking work into phases (DB → Backend → Frontend) kept context focused
   - Each prompt built on previous results, allowing validation at each step
   - Pattern: "Create X, then verify, then create Y that uses X"

2. **Database-First Approach**
   - Starting with SQL schema gave clear data model
   - EF Core scaffolding from DB was fast and accurate
   - Reduced model mismatches between DB and code

3. **Specific Technology Constraints**
   - Naming exact tools (HotChocolate, Apollo Client 3.8) got precise code
   - Version numbers prevented compatibility issues (mostly)
   - Free/open-source constraint was respected throughout

4. **Architecture-First Prompts**
   - Asking for clean architecture upfront created good structure
   - Layer separation (API/Domain/Infrastructure) maintained consistently
   - GraphQL schema design before implementation helped

### What Didn't Work ❌

1. **Latest Package Versions**
   - Apollo Client v4 had breaking changes (missing exports, rxjs dependency)
   - Tailwind CSS v4 changed PostCSS plugin structure
   - **Lesson:** Pin versions or expect troubleshooting time

2. **Assuming "Complete" Meant Feature-Complete**
   - Generated basic structure but not full features (no auth, no Kanban board)
   - AI created placeholders (Login link) without actual implementation
   - **Lesson:** Be explicit about "working end-to-end features" vs "scaffolding"

3. **TypeScript Intellisense vs Runtime**
   - VS Code showed errors that didn't exist at runtime (caching issues)
   - Caused confusion and extra troubleshooting
   - **Lesson:** Test in browser, not just by IDE errors

4. **Missing Explicit UI/UX Requirements**
   - Requested "task board" but got table view instead of Kanban
   - Needed to specify "drag-drop columns like Trello"
   - **Lesson:** Include UI mockup description or reference designs

### Best Prompting Patterns 🎯

1. **"Create → Verify → Extend" Pattern**

   ```
   Good: "Create SQL tables" → run scripts → "Now scaffold EF models from DB"
   Bad: "Create tables and EF models" (might create mismatches)
   ```

2. **Technology Stack Declaration**

   ```
   Good: "Using HotChocolate 13.x for GraphQL in .NET 8"
   Bad: "Add GraphQL" (might choose different library)
   ```

3. **File-by-File for Complex Logic**

   ```
   Good: "Create Query.cs with GetProjects including filtering"
   Bad: "Implement all GraphQL operations" (too broad)
   ```

4. **Include Error Messages Verbatim**

   ```
   Good: Copy-paste full error + stack trace
   Bad: "Apollo Client isn't working"
   ```

5. **Reference Existing Code**
   ```
   Good: "Using the existing TaskManagementDbContext, add a new query"
   Bad: Starting from scratch each time
   ```

### Recommendations for Future Projects 💡

1. **Start with Feature List + Acceptance Criteria**
   - Define "done" clearly (e.g., "user can create task via modal form")
   - Include UI behavior descriptions
   - Specify authentication/authorization upfront

2. **Plan for Dependency Issues**
   - Budget time for package version conflicts
   - Use --legacy-peer-deps flag proactively with React 19
   - Pin all package versions in initial setup

3. **Validate Incrementally**
   - Run backend after each GraphQL change
   - Check browser after each React component
   - Don't accumulate multiple changes before testing

4. **Documentation as You Go**
   - Log prompts immediately in README
   - Capture "what changed" and "why" in real-time
   - Screenshots help document UI state

5. **Be Specific About Interactivity**
   - "Clickable button that opens modal" not just "button"
   - "Drag-drop between columns" not just "task board"
   - "Form validation with error messages" not just "form"

---

## How to Run

### Prerequisites

- **.NET 8 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Node.js 18+** - [Download](https://nodejs.org/)
- **SQL Server LocalDB** - Included with Visual Studio or [Download SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- **sqlcmd CLI** - For running database scripts

### Setup from Scratch

**1. Clone or navigate to the project folder:**

```powershell
cd C:\ze_courses\TaskManagementApp
```

**2. Create the database and seed data:**

```powershell
sqlcmd -S "(localdb)\mssqllocaldb" -i "database\scripts\01_CreateDatabase.sql"
sqlcmd -S "(localdb)\mssqllocaldb" -i "database\scripts\02_CreateTables.sql"
sqlcmd -S "(localdb)\mssqllocaldb" -i "database\scripts\03_SeedData.sql"
sqlcmd -S "(localdb)\mssqllocaldb" -i "database\scripts\04_UpdatePasswords.sql"
```

**3. Install backend dependencies and run:**

```powershell
cd backend\TaskManagement.API
dotnet restore
dotnet run
```

Backend will start on: **http://localhost:5113**

**4. Install frontend dependencies and run (in new terminal):**

```powershell
cd frontend
npm install --legacy-peer-deps
npm run dev
```

Frontend will start on: **http://localhost:5173**

### Login Credentials

- **Admin:** `admin@taskapp.com` / `Admin123!`
- **User:** `john.doe@example.com` / `User123!`
- **User:** `jane.smith@example.com` / `User123!`

### Access Points

- **Frontend:** http://localhost:5173
- **Backend GraphQL API:** http://localhost:5113/graphql
- **Database:** (localdb)\mssqllocaldb - TaskManagementDB

---

## 🔧 Refactoring Project (In Progress)

**Status:** Architecture Improvement Phase  
**Goal:** Elevate from 6.5/10 (junior/mid) to 8.5/10 (senior level)  
**Progress:** 0% (0 of 14 critical tasks)

After completing the initial implementation, a comprehensive technical review identified architectural improvements needed for senior-level quality:

### Review Documents

Complete technical assessment available in `docs/review/`:

- **Grade:** 6.5/10 (currently)
- **Target:** 8.5/10 (senior level)
- **Critical Issues:** Empty domain layer, no repository pattern, zero test coverage
- **Improvement Plan:** 28-36 hours of refactoring across 14 prioritized tasks

### Refactoring Documentation

See `docs/refactoring/` for complete improvement workflow:

- **[README.md](./docs/refactoring/README.md)** - Refactoring overview and strategy
- **[WORKFLOW.md](./docs/refactoring/WORKFLOW.md)** - Two-session collaboration process
- **[PROGRESS.md](./docs/refactoring/PROGRESS.md)** - Real-time task tracking
- **[tasks/](./docs/refactoring/tasks/)** - Detailed task specifications

### What's Being Improved

**Phase 1: Architecture (16-20h)**

- ⏳ Rich domain layer with business logic
- ⏳ Repository pattern for data abstraction
- ⏳ Unit of Work for transaction management
- ⏳ Service layer separating business logic
- ⏳ FluentValidation for centralized validation

**Phase 2: Testing (12-16h)**

- ⏳ Unit test infrastructure (xUnit, Moq)
- ⏳ Domain entity tests (70%+ coverage)
- ⏳ Service layer tests
- ⏳ GraphQL integration tests

**Current Task:** Task 1.1 - Domain Layer Foundation ([specification](./docs/refactoring/tasks/task-1.1-domain-entities.md))

### Why Document This?

This refactoring demonstrates:

- ✅ Ability to identify architectural issues
- ✅ Professional code review process
- ✅ Commitment to quality improvement
- ✅ Understanding of Clean Architecture principles
- ✅ Growth mindset and continuous learning

**Note:** The original implementation successfully met all course requirements. This refactoring is voluntary improvement work to achieve senior-level architecture quality.

---

## License

MIT (Educational project)
