# Task Management App - Smoke Test Scenarios

**Test Date:** January 26, 2026  
**Backend:** http://localhost:5113  
**Frontend:** http://localhost:5173  
**GraphQL Playground:** http://localhost:5113/graphql/

---

## Pre-Test Setup

### 1. Start Backend Server

```powershell
cd C:\ze_courses\TaskManagementApp\backend\TaskManagement.API
dotnet run
```

**Expected:** Server starts on http://localhost:5113

### 2. Start Frontend Development Server

```powershell
cd C:\ze_courses\TaskManagementApp\frontend
npm run dev
```

**Expected:** Frontend starts on http://localhost:5173

### 3. Verify Database Connection

- Backend console should show successful SQL Server connection
- No database connection errors in logs

---

## Test Credentials

| Role   | Email                  | Password  |
| ------ | ---------------------- | --------- |
| Admin  | admin@taskapp.com      | Admin123! |
| User 1 | john.doe@example.com   | User123!  |
| User 2 | jane.smith@example.com | User123!  |

---

## 1. Visitor (Unauthenticated) Tests

### Test 1.1: Homepage Access

**Steps:**

1. Navigate to http://localhost:5173
2. Verify homepage loads

**Expected Results:**

- ✅ Homepage displays with "Task Management System" heading
- ✅ "Login" and "Register" buttons visible
- ✅ No authentication errors

### Test 1.2: Login Page Access

**Steps:**

1. Click "Login" button or navigate to /login
2. Verify login form displays

**Expected Results:**

- ✅ Email and password fields visible
- ✅ "Login" submit button present
- ✅ Link to "Register" page available

### Test 1.3: Register Page Access

**Steps:**

1. Click "Register" link or navigate to /register
2. Verify registration form displays

**Expected Results:**

- ✅ First Name, Last Name, Email, Password, Confirm Password fields visible
- ✅ "Register" submit button present
- ✅ Link to "Login" page available

### Test 1.4: Protected Route Redirect

**Steps:**

1. Try to navigate to /dashboard directly (without login)
2. Observe behavior

**Expected Results:**

- ✅ Redirected to /login page
- ✅ Cannot access dashboard without authentication

### Test 1.5: Admin Route Protection

**Steps:**

1. Try to navigate to /admin directly (without login)
2. Observe behavior

**Expected Results:**

- ✅ Redirected to /login page
- ✅ Cannot access admin panel without authentication

### Test 1.6: 404 Page

**Steps:**

1. Navigate to /invalid-route-xyz
2. Verify 404 page displays

**Expected Results:**

- ✅ NotFoundPage displays with "404 - Page Not Found" message
- ✅ "Go Home" button present
- ✅ "Go to Dashboard" button present
- ✅ No blank page or crash

---

## 2. User Registration Tests

### Test 2.1: Successful Registration

**Steps:**

1. Navigate to /register
2. Fill in form:
   - First Name: "Test"
   - Last Name: "User"
   - Email: "testuser@example.com"
   - Password: "Test123!"
   - Confirm Password: "Test123!"
3. Click "Register"

**Expected Results:**

- ✅ Registration succeeds
- ✅ Automatically logged in
- ✅ Redirected to /dashboard
- ✅ JWT token stored in localStorage
- ✅ User sees DashboardLayout with empty projects

### Test 2.2: Duplicate Email Validation

**Steps:**

1. Try to register with existing email (john.doe@example.com)
2. Observe error message

**Expected Results:**

- ✅ Registration fails
- ✅ Error message: "User with this email already exists"
- ✅ User remains on registration page

### Test 2.3: Password Validation

**Steps:**

1. Try to register with password "123" (too short)
2. Observe validation error

**Expected Results:**

- ✅ Client-side validation prevents submission
- ✅ Password field shows "minLength: 8" validation

### Test 2.4: Password Mismatch

**Steps:**

1. Enter different values in Password and Confirm Password
2. Try to submit

**Expected Results:**

- ✅ Validation error shown
- ✅ Registration prevented

---

## 3. User Login Tests

### Test 3.1: Successful Login (Regular User)

**Steps:**

1. Navigate to /login
2. Enter:
   - Email: john.doe@example.com
   - Password: User123!
3. Click "Login"

**Expected Results:**

- ✅ Login succeeds
- ✅ Redirected to /dashboard
- ✅ User sees "John Doe" in sidebar
- ✅ "My Projects" page shows John's 2 projects only
- ✅ No admin badge visible

### Test 3.2: Successful Login (Admin User)

**Steps:**

1. Login with admin@taskapp.com / Admin123!

**Expected Results:**

- ✅ Login succeeds
- ✅ Redirected to /dashboard
- ✅ "Admin" badge visible in sidebar
- ✅ "Admin Panel" link visible in sidebar
- ✅ Admin sees ALL 3 projects (not just owned ones)

### Test 3.3: Invalid Credentials

**Steps:**

1. Try to login with wrong password

**Expected Results:**

- ✅ Login fails
- ✅ Error message: "Invalid email or password"
- ✅ User remains on login page

### Test 3.4: Session Persistence

**Steps:**

1. Login successfully
2. Refresh the page
3. Check if still logged in

**Expected Results:**

- ✅ User remains logged in after refresh
- ✅ JWT token persists in localStorage
- ✅ User info still displayed

---

## 4. Regular User - Project Management Tests

**(Login as john.doe@example.com / User123!)**

### Test 4.1: View Projects List

**Steps:**

1. Login as John
2. Navigate to /dashboard (default page)

**Expected Results:**

- ✅ Page title: "My Projects"
- ✅ Shows exactly 2 projects (John's projects only)
- ✅ Project cards display: name, description, owner name
- ✅ "New Project" button visible

### Test 4.2: Create New Project

**Steps:**

1. Click "New Project" button
2. Fill in modal:
   - Name: "Test Project"
   - Description: "This is a test project"
3. Click "Create"

**Expected Results:**

- ✅ Modal opens with form
- ✅ Project created successfully
- ✅ Modal closes
- ✅ New project appears in list
- ✅ Owner is automatically set to logged-in user (John)

### Test 4.3: Project Name Validation

**Steps:**

1. Try to create project with 201-character name (exceeds maxLength: 200)

**Expected Results:**

- ✅ Client-side validation prevents input beyond 200 chars
- ✅ Backend validation rejects if bypassed (GraphQLException)

### Test 4.4: View Project Detail

**Steps:**

1. Click on any project card
2. Navigate to project detail page

**Expected Results:**

- ✅ Redirected to /dashboard/projects/:id
- ✅ Project name and description displayed
- ✅ "Edit Project" and "Delete Project" buttons visible
- ✅ Kanban board shows project's tasks (if any)
- ✅ Three columns: Todo, In Progress, Done

### Test 4.5: Edit Project

**Steps:**

1. On project detail page, click "Edit Project"
2. Modify name and description
3. Click "Save"

**Expected Results:**

- ✅ EditProjectModal opens with pre-filled data
- ✅ Changes saved successfully
- ✅ Project detail page updates
- ✅ Modal closes

### Test 4.6: Delete Project

**Steps:**

1. On project detail page, click "Delete Project"
2. Confirm deletion

**Expected Results:**

- ✅ Confirmation dialog appears
- ✅ After confirm, project deleted
- ✅ Redirected to /dashboard
- ✅ Project no longer appears in list
- ✅ All associated tasks deleted (cascade)

---

## 5. Regular User - Task Management Tests

**(Login as john.doe@example.com / User123!)**

### Test 5.1: View Tasks Page

**Steps:**

1. Navigate to /dashboard/tasks
2. View Kanban board

**Expected Results:**

- ✅ Page title: "My Tasks"
- ✅ Shows only John's tasks across all his projects
- ✅ Tasks organized in 3 columns (Todo, In Progress, Done)
- ✅ Tasks sorted by priority within each column
- ✅ "New Task" button visible

### Test 5.2: Create New Task

**Steps:**

1. Click "New Task" button
2. Fill in form:
   - Title: "Test Task"
   - Description: "Test description"
   - Project: Select from dropdown
   - Priority: "High"
   - Status: "Todo"
3. Click "Create"

**Expected Results:**

- ✅ CreateTaskModal opens
- ✅ Project dropdown shows user's projects only
- ✅ Task created successfully
- ✅ Task appears in correct column (Todo)
- ✅ Task shows priority badge (orange for High)

### Test 5.3: Change Task Status via Dropdown

**Steps:**

1. On a Todo task, click status dropdown
2. Select "In Progress"

**Expected Results:**

- ✅ Status dropdown opens with 3 options
- ✅ Task moves to "In Progress" column immediately
- ✅ GraphQL mutation succeeds
- ✅ Change persists on page refresh

### Test 5.4: Task Priority Sorting

**Steps:**

1. Observe task order within each column

**Expected Results:**

- ✅ Within each column, tasks sorted:
  - Critical (red) at top
  - High (orange)
  - Medium (yellow)
  - Low (green) at bottom

### Test 5.5: Edit Task

**Steps:**

1. Click on a task card
2. Modify title, description, priority
3. Click "Save"

**Expected Results:**

- ✅ EditTaskModal opens with current values
- ✅ Changes saved successfully
- ✅ Task card updates
- ✅ Modal closes

### Test 5.6: Delete Task

**Steps:**

1. On TasksPage, click "Delete" button (🗑️) on any task card
2. Observe confirmation dialog
3. Click "Cancel"
4. Click "Delete" button again
5. Click "Delete Task" in confirmation

**Expected Results:**

- ✅ Delete button visible alongside Edit button in task card
- ✅ Confirmation dialog appears with task title
- ✅ Dialog warns "This action cannot be undone"
- ✅ "Cancel" closes dialog without deleting
- ✅ "Delete Task" removes task from board
- ✅ Task list refetches automatically
- ✅ Deleted task no longer appears in any column

### Test 5.7: Delete Task from Project View

**Steps:**

1. Navigate to project detail page
2. Click "Delete" button on a task in the Kanban board
3. Confirm deletion

**Expected Results:**

- ✅ Delete button available on task cards
- ✅ Confirmation dialog appears
- ✅ Task deleted from project's task list
- ✅ Kanban board updates immediately

### Test 5.8: Task Validation

**Steps:**

1. Try to create task with 256-character title (exceeds maxLength: 255)

**Expected Results:**

- ✅ Client-side validation prevents input
- ✅ Backend validation rejects if bypassed

---

## 6. Admin Panel Tests

**(Login as admin@taskapp.com / Admin123!)**

### Test 6.1: Access Admin Panel

**Steps:**

1. Login as admin
2. Click "Admin Panel" link in sidebar

**Expected Results:**

- ✅ Redirected to /admin
- ✅ AdminLayout with purple theme loads
- ✅ Sidebar shows: Dashboard, Users, All Projects, All Tasks
- ✅ Yellow "Admin" badge visible
- ✅ "Back to My Dashboard" link present
- ✅ SystemStatsPage (dashboard) displays by default

### Test 6.2: View System Statistics

**Steps:**

1. Verify SystemStatsPage content

**Expected Results:**

- ✅ Total Users count displayed
- ✅ Total Projects count displayed
- ✅ Total Tasks count displayed
- ✅ Task Status Breakdown (progress bars for Todo, In Progress, Done)
- ✅ Task Priority Breakdown (counts for Critical, High, Medium, Low)
- ✅ Projects by Owner list

### Test 6.3: View All Users

**Steps:**

1. Click "Users" in admin sidebar
2. Navigate to /admin/users

**Expected Results:**

- ✅ UsersManagementPage displays
- ✅ Table shows ALL users (admin, john, jane, etc.)
- ✅ Columns: ID, Name, Email, Role, Created Date, Actions
- ✅ "Create New User" button visible
- ✅ Edit and Delete buttons for each user

### Test 6.4: Create New User (Admin Function)

**Steps:**

1. Click "Create New User"
2. Fill in form:
   - First Name: "New"
   - Last Name: "Admin"
   - Email: "newadmin@example.com"
   - Password: "Admin456!"
   - Confirm Password: "Admin456!"
   - Role: Select "Admin"
3. Click "Create User"

**Expected Results:**

- ✅ CreateUserModal opens
- ✅ Role dropdown has "User" and "Admin" options
- ✅ User created successfully
- ✅ New user appears in table immediately
- ✅ Password is hashed with BCrypt in database
- ✅ Modal closes

### Test 6.5: Edit User (Admin Function)

**Steps:**

1. Click "Edit" on any user
2. Change first name to "Updated"
3. Change role from "User" to "Admin"
4. Click "Save Changes"

**Expected Results:**

- ✅ EditUserModal opens with pre-filled data
- ✅ Changes saved successfully
- ✅ Table updates with new data
- ✅ Modal closes

### Test 6.6: Edit Own Account (Self-Role Protection)

**Steps:**

1. As admin, click "Edit" on your own account (admin@taskapp.com)
2. Try to change your role from "Admin" to "User"

**Expected Results:**

- ✅ Role dropdown is DISABLED
- ✅ Message: "You cannot change your own role"
- ✅ Can change other fields (name, password)
- ✅ Backend prevents self-demotion if bypassed

### Test 6.7: Reset User Password

**Steps:**

1. Edit any user
2. Fill in "New Password" and "Confirm New Password"
3. Save

**Expected Results:**

- ✅ Password fields are optional (can leave blank)
- ✅ If filled, password is validated (min 8 chars)
- ✅ New password is hashed with BCrypt
- ✅ User can login with new password

### Test 6.8: Delete User

**Steps:**

1. Click "Delete" on any user (not yourself)
2. Confirm deletion

**Expected Results:**

- ✅ Confirmation dialog appears
- ✅ Warning message about cascade (projects/tasks will be deleted)
- ✅ User deleted successfully
- ✅ User's projects and tasks also deleted (cascade)
- ✅ User removed from table

### Test 6.9: Self-Deletion Protection

**Steps:**

1. Try to delete your own admin account

**Expected Results:**

- ✅ Delete button still visible
- ✅ If clicked, backend rejects with error
- ✅ Error message: "You cannot delete your own account"
- ✅ Account remains intact

### Test 6.10: View All Projects (Admin)

**Steps:**

1. Click "All Projects" in admin sidebar
2. Navigate to /admin/projects

**Expected Results:**

- ✅ AllProjectsPage displays
- ✅ Shows ALL projects from ALL users (not filtered)
- ✅ Each project card shows owner information
- ✅ Projects have purple left border (admin theme)
- ✅ Total project count displayed
- ✅ Clicking project navigates to detail page

### Test 6.11: View All Tasks (Admin)

**Steps:**

1. Click "All Tasks" in admin sidebar
2. Navigate to /admin/tasks

**Expected Results:**

- ✅ AllTasksPage displays
- ✅ Kanban board shows ALL tasks from ALL users
- ✅ Statistics row shows: Total, Todo, In Progress, Done counts
- ✅ Admin can change status of any task
- ✅ Admin can edit any task

### Test 6.12: Admin Can Modify Any Project/Task

**Steps:**

1. As admin, navigate to /dashboard/projects
2. Open a project owned by another user (e.g., John's project)
3. Try to edit or delete it

**Expected Results:**

- ✅ Admin can edit any project (backend allows)
- ✅ Admin can delete any project (backend allows)
- ✅ Admin can modify any task
- ✅ Backend verifies admin role before allowing changes

### Test 6.13: Admin Can Delete Any Task

**Steps:**

1. As admin, navigate to /admin/tasks (All Tasks page)
2. Click "Delete" button on any task
3. Confirm deletion

**Expected Results:**

- ✅ Delete button available on all task cards
- ✅ Confirmation dialog appears
- ✅ Admin can delete tasks owned by any user
- ✅ Task removed from All Tasks view
- ✅ ActivityLog records deletion

### Test 6.14: View Activity Log

**Steps:**

1. As admin, click "Activity Log" in admin sidebar
2. Navigate to /admin/activity

**Expected Results:**

- ✅ ActivityLogsPage displays
- ✅ Timeline shows recent activity (newest first)
- ✅ Each entry shows: icon, user, action, entity type, entity ID, timestamp
- ✅ Actions color-coded: 🟢 Created (green), 🟡 Updated (yellow), 🔴 Deleted (red)
- ✅ "Filter by Type" dropdown visible
- ✅ Auto-refresh message: "Auto-refreshes every 30 seconds"
- ✅ Total logs count displayed

### Test 6.15: Filter Activity Logs

**Steps:**

1. On Activity Log page, select filter: "Projects"
2. Observe filtered results
3. Change to "Tasks"
4. Change back to "All Types"

**Expected Results:**

- ✅ "Projects" filter shows only Project-related activity
- ✅ "Tasks" filter shows only Task-related activity
- ✅ "Comments" filter shows only Comment-related activity
- ✅ "Users" filter shows only User-related activity
- ✅ "All Types" shows all activity
- ✅ Page refetches data on filter change

### Test 6.16: View Activity Details

**Steps:**

1. Find an activity entry with changes (e.g., "updated")
2. Click "▶ View Details" button
3. Observe expanded details

**Expected Results:**

- ✅ "View Details" button expands/collapses
- ✅ Changes JSON displayed in formatted code block
- ✅ Dark background with syntax highlighting
- ✅ Button changes to "▼ View Details" when expanded
- ✅ Multiple entries can be expanded simultaneously

### Test 6.17: Verify Deleted Items in Activity Log

**Steps:**

1. Delete a task from /admin/tasks
2. Navigate to /admin/activity
3. Find the deletion entry

**Expected Results:**

- ✅ Deleted task appears in activity log with 🔴 red icon
- ✅ Shows: "User deleted Task #42"
- ✅ Timestamp shows "just now" or "X minutes ago"
- ✅ User information preserved (who deleted it)
- ✅ ActivityLog preserves audit trail even after hard delete

---

## 7. Data Isolation Tests

### Test 7.1: User Cannot See Other User's Projects

**Steps:**

1. Login as john.doe@example.com
2. Navigate to /dashboard
3. Check projects list

**Expected Results:**

- ✅ John sees ONLY his 2 projects
- ✅ Jane's projects NOT visible
- ✅ Admin's projects NOT visible

### Test 7.2: User Cannot Edit Other User's Projects

**Steps:**

1. As John, try to navigate to a project owned by Jane (if ID known)
2. Or intercept GraphQL request and change project ID

**Expected Results:**

- ✅ Backend returns error: "Project with ID X not found" (filtered by owner)
- ✅ Or "You don't have permission to update this project"
- ✅ GraphQL query filters by ownerId

### Test 7.3: User Cannot Access Admin Routes

**Steps:**

1. Login as regular user (john.doe@example.com)
2. Try to navigate to /admin

**Expected Results:**

- ✅ AdminLayout redirects to /dashboard (checks user.role !== "Admin")
- ✅ User cannot access /admin/users
- ✅ Backend mutations reject non-admin (401 Unauthorized)

---

## 8. Error Handling Tests

### Test 8.1: GraphQL Error Handling

**Steps:**

1. Trigger a GraphQL error (e.g., create task with invalid projectId)
2. Observe error message

**Expected Results:**

- ✅ User-friendly alert message shown
- ✅ No stack trace visible to user
- ✅ Error details shown in alert (e.g., "Project not found")

### Test 8.2: Network Error Handling

**Steps:**

1. Stop backend server
2. Try to login or perform any operation

**Expected Results:**

- ✅ Error message shown
- ✅ Application doesn't crash
- ✅ User can retry after server restarts

### Test 8.3: ErrorBoundary Test

**Steps:**

1. Trigger a React render error (manually edit component to throw)
2. Observe behavior

**Expected Results:**

- ✅ ErrorBoundary catches error
- ✅ Fallback UI displayed: "Something went wrong"
- ✅ "Go back to dashboard" button present
- ✅ Application doesn't white-screen

### Test 8.4: 404 Error for Invalid Routes

**Steps:**

1. Navigate to /dashboard/invalid-page

**Expected Results:**

- ✅ NotFoundPage displays
- ✅ "404 - Page Not Found" message
- ✅ Navigation buttons work

---

## 9. Input Validation Tests

### Test 9.1: Email Validation

**Steps:**

1. Try to register with invalid email format (e.g., "notanemail")

**Expected Results:**

- ✅ HTML5 email validation prevents submission
- ✅ Input type="email" enforces format

### Test 9.2: MaxLength Validation (Frontend)

**Steps:**

1. Try to type more than maxLength in various fields:
   - Project name: 200 chars
   - Project description: 2000 chars
   - Task title: 255 chars

**Expected Results:**

- ✅ Input fields prevent typing beyond maxLength
- ✅ HTML maxLength attribute enforced

### Test 9.3: MaxLength Validation (Backend)

**Steps:**

1. Bypass frontend and send 201-char project name via GraphQL

**Expected Results:**

- ✅ Backend mutation rejects
- ✅ Error: "Project name must be between 1 and 200 characters"
- ✅ GraphQLException thrown

### Test 9.4: Whitespace Trimming

**Steps:**

1. Create project with leading/trailing spaces: " Test Project "

**Expected Results:**

- ✅ Backend trims input to "Test Project"
- ✅ Stored in database without extra spaces

---

## 10. Authentication & Authorization Tests

### Test 10.1: JWT Token Expiration

**Steps:**

1. Login and get JWT token
2. Wait for token to expire (if expiration configured)
3. Try to perform an operation

**Expected Results:**

- ✅ Expired token rejected by backend
- ✅ User logged out
- ✅ Redirected to login page

### Test 10.2: Missing Authorization Header

**Steps:**

1. Remove JWT token from Apollo Client headers
2. Try to perform an operation

**Expected Results:**

- ✅ Backend rejects request
- ✅ 401 Unauthorized error

### Test 10.3: Invalid JWT Token

**Steps:**

1. Modify JWT token in localStorage
2. Try to perform an operation

**Expected Results:**

- ✅ Backend rejects invalid token
- ✅ User logged out
- ✅ Error message shown

---

## 11. Logout Tests

### Test 11.1: Logout Function

**Steps:**

1. Login successfully
2. Click "Logout" button in sidebar

**Expected Results:**

- ✅ JWT token removed from localStorage
- ✅ Apollo Client cache cleared
- ✅ Redirected to / (homepage)
- ✅ Cannot access protected routes anymore

---

## 12. Performance & UX Tests

### Test 12.1: Loading States

**Steps:**

1. Observe loading indicators during data fetching

**Expected Results:**

- ✅ "Loading projects..." shown while fetching
- ✅ "Loading tasks..." shown while fetching
- ✅ Button shows "Creating..." / "Saving..." during mutations

### Test 12.2: Empty States

**Steps:**

1. Create a new user with no projects/tasks
2. Navigate to /dashboard and /dashboard/tasks

**Expected Results:**

- ✅ Projects page: "No projects yet. Create your first project!"
- ✅ Tasks page: Empty Kanban board with message

### Test 12.3: Modal Interactions

**Steps:**

1. Open any modal (CreateProject, CreateTask, etc.)
2. Click outside modal or press ESC

**Expected Results:**

- ✅ Modal closes on outside click
- ✅ Form resets when reopened

---

## 13. Critical Security Tests

### Test 13.1: SQL Injection Prevention

**Steps:**

1. Try to inject SQL in login email: `admin'; DROP TABLE Users;--`

**Expected Results:**

- ✅ Entity Framework parameterizes queries
- ✅ No SQL injection possible
- ✅ Login fails safely

### Test 13.2: XSS Prevention

**Steps:**

1. Create project with name: `<script>alert('XSS')</script>`

**Expected Results:**

- ✅ React escapes HTML by default
- ✅ Script not executed
- ✅ Displayed as plain text

### Test 13.3: Password Hashing Verification

**Steps:**

1. Check database Users table
2. Verify PasswordHash column

**Expected Results:**

- ✅ Passwords stored as BCrypt hashes (starts with `$2a$`)
- ✅ No plain text passwords in database

---

## Test Summary Template

After completing all tests, fill in this summary:

| Category         | Total Tests | Passed | Failed | Notes |
| ---------------- | ----------- | ------ | ------ | ----- |
| Visitor Tests    | 6           |        |        |       |
| Registration     | 4           |        |        |       |
| Login            | 4           |        |        |       |
| User Projects    | 6           |        |        |       |
| User Tasks       | 8           |        |        |       |
| Admin Panel      | 17          |        |        |       |
| Data Isolation   | 3           |        |        |       |
| Error Handling   | 4           |        |        |       |
| Input Validation | 4           |        |        |       |
| Auth & Security  | 3           |        |        |       |
| Logout           | 1           |        |        |       |
| UX & Performance | 3           |        |        |       |
| Security         | 3           |        |        |       |
| **TOTAL**        | **67**      |        |        |       |

---

## Critical Issues to Report

Document any critical issues found during testing:

1. **Issue:** [Description]
   - **Steps to Reproduce:**
   - **Expected:**
   - **Actual:**
   - **Severity:** Critical / High / Medium / Low

---

## Post-Test Actions

- [ ] All critical issues resolved
- [ ] Backend and Frontend build without errors
- [ ] No console errors in browser
- [ ] No unhandled exceptions in backend logs
- [ ] Ready for deployment/demo
