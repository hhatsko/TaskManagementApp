# Authentication & Authorization Implementation Summary

## Overview

Complete authentication and authorization system implemented with JWT tokens, BCrypt password hashing, and role-based access control.

## Architecture

### Backend Components

#### 1. Authentication Mutations (`Mutation.cs`)

**Location:** `backend/TaskManagement.API/GraphQL/Mutation.cs`

**Features:**

- **Login:** Validates credentials with BCrypt, returns JWT token
- **Register:** Creates new user with hashed password

**Key Code:**

```csharp
public async Task<AuthPayload> Login(string email, string password, [Service] TaskManagementDbContext context)
{
    var user = await context.Users.FirstOrDefaultAsync(u => u.Email == email);
    if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        throw new GraphQLException("Invalid email or password");

    var token = GenerateJwtToken(user);
    return new AuthPayload { Token = token, User = user };
}
```

#### 2. Password Hashing

**Library:** BCrypt.Net-Next v4.0.3
**Rounds:** 11 (default)

**Sample Hashes:**

- Admin: `$2a$11$xYz...` (Admin123!)
- Users: `$2a$11$abc...` (User123!)

#### 3. Authorization on Queries (`Query.cs`)

**Attributes:** `[Authorize]`

**User Data Filtering:**

```csharp
[Authorize]
public async Task<List<Project>> GetProjects([Service] TaskManagementDbContext context, ClaimsPrincipal claimsPrincipal)
{
    var userId = int.Parse(claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    var role = claimsPrincipal.FindFirst(ClaimTypes.Role)?.Value;

    if (role == "Admin")
        return await context.Projects.Include(p => p.Owner).ToListAsync();

    return await context.Projects
        .Include(p => p.Owner)
        .Where(p => p.OwnerId == userId)
        .ToListAsync();
}
```

#### 4. JWT Configuration (`Program.cs`)

**Features:**

- Validates issuer and audience
- Uses symmetric security key
- Maps ClaimTypes.NameIdentifier and ClaimTypes.Role

### Frontend Components

#### 1. Auth Context (`AuthContext.tsx`)

**Location:** `frontend/src/contexts/AuthContext.tsx`

**State Management:**

```typescript
interface User {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  role: string;
}

interface AuthContextType {
  user: User | null;
  token: string | null;
  login: (email: string, password: string) => Promise<void>;
  register: (
    email: string,
    password: string,
    firstName: string,
    lastName: string,
  ) => Promise<void>;
  logout: () => void;
  isAuthenticated: boolean;
  isAdmin: boolean;
}
```

**Features:**

- Stores user and token in localStorage
- Provides computed properties: `isAuthenticated`, `isAdmin`
- Auto-restores session on page load
- Clears state on logout

#### 2. Apollo Client Configuration (`apolloClient.ts`)

**Location:** `frontend/src/lib/apolloClient.ts`

**Authorization Link:**

```typescript
const authLink = setContext((_, { headers }) => {
  const token = localStorage.getItem("token");
  return {
    headers: {
      ...headers,
      authorization: token ? `Bearer ${token}` : "",
    },
  };
});
```

**Features:**

- Automatically attaches JWT token to all GraphQL requests
- Reads token from localStorage
- Sends as `Authorization: Bearer <token>` header

#### 3. Login Page (`LoginPage.tsx`)

**Location:** `frontend/src/pages/LoginPage.tsx`

**Features:**

- Email and password form
- Error handling and display
- Loading state during authentication
- Redirects to /dashboard on success
- Link to registration page

#### 4. Register Page (`RegisterPage.tsx`)

**Location:** `frontend/src/pages/RegisterPage.tsx`

**Features:**

- First name, last name, email, password fields
- Creates new user account
- Auto-login after registration
- Redirects to /dashboard
- Link to login page

#### 5. Protected Route Component (`ProtectedRoute.tsx`)

**Location:** `frontend/src/components/ProtectedRoute.tsx`

**Features:**

```typescript
interface ProtectedRouteProps {
  children: ReactNode;
  requireAdmin?: boolean;
}

export default function ProtectedRoute({ children, requireAdmin = false }) {
  const { isAuthenticated, isAdmin } = useAuth();

  if (!isAuthenticated) return <Navigate to="/login" replace />;
  if (requireAdmin && !isAdmin) return <Navigate to="/dashboard" replace />;

  return <>{children}</>;
}
```

**Usage:**

- Wraps protected routes in App.tsx
- Redirects to /login if not authenticated
- Redirects to /dashboard if user tries to access admin-only route

#### 6. Dashboard Layout (`DashboardLayout.tsx`)

**Location:** `frontend/src/layouts/DashboardLayout.tsx`

**Features:**

- Displays user name: `{user.firstName} {user.lastName}`
- Shows "Admin" badge for admin users
- Sidebar navigation with:
  - My Projects
  - My Tasks
  - Activity
  - Admin Panel (admins only)
  - Logout button
- Responsive layout with sidebar and main content area

#### 7. GraphQL Mutations (`authMutations.ts`)

**Location:** `frontend/src/graphql/authMutations.ts`

**Mutations:**

```graphql
mutation Login($email: String!, $password: String!) {
  login(email: $email, password: $password) {
    token
    user {
      id
      email
      firstName
      lastName
      role
    }
  }
}

mutation Register(
  $email: String!
  $password: String!
  $firstName: String!
  $lastName: String!
) {
  register(
    email: $email
    password: $password
    firstName: $firstName
    lastName: $lastName
  ) {
    token
    user {
      id
      email
      firstName
      lastName
      role
    }
  }
}
```

## Routing Configuration

### App.tsx Structure

```
<ApolloProvider>
  <AuthProvider>
    <BrowserRouter>
      <Routes>
        {/* Public Routes */}
        <Route path="/" element={<MainLayout />}>
          <Route index element={<HomePage />} />
          <Route path="login" element={<LoginPage />} />
          <Route path="register" element={<RegisterPage />} />
        </Route>

        {/* Protected Routes */}
        <Route path="/dashboard" element={<ProtectedRoute><DashboardLayout /></ProtectedRoute>}>
          <Route index element={<ProjectsPage />} />
          <Route path="tasks" element={<TasksPage />} />
        </Route>

        <Route path="*" element={<NotFoundPage />} />
      </Routes>
    </BrowserRouter>
  </AuthProvider>
</ApolloProvider>
```

## Data Flow

### Login Sequence

1. User enters email/password on LoginPage
2. LoginPage calls `login()` from AuthContext
3. AuthContext executes LOGIN mutation via Apollo
4. Backend validates credentials with BCrypt
5. Backend generates JWT token with user claims
6. Token and user returned to frontend
7. AuthContext stores in state and localStorage
8. User redirected to /dashboard
9. All subsequent requests include token via authLink

### Data Access Sequence

1. User navigates to /dashboard/projects
2. ProjectsPage executes GET_PROJECTS query
3. Apollo Client attaches token via authLink
4. Backend Query.GetProjects method:
   - Validates JWT token via [Authorize]
   - Extracts userId and role from claims
   - Filters projects based on role:
     - Admin: returns all projects
     - User: returns only owned projects
5. GraphQL returns filtered data
6. Frontend displays projects

### Logout Sequence

1. User clicks Logout button
2. DashboardLayout calls `logout()` from AuthContext
3. AuthContext clears state (user = null, token = null)
4. localStorage cleared
5. User redirected to home page
6. Protected routes now redirect to /login

## Security Features

### Password Security

- ✅ BCrypt hashing with 11 rounds
- ✅ Passwords never stored in plain text
- ✅ Unique salt per password
- ✅ Resistant to rainbow table attacks

### JWT Token Security

- ✅ Signed with secret key
- ✅ Includes expiration claim
- ✅ Contains minimal user claims (id, email, role)
- ✅ Validated on every request

### Authorization

- ✅ `[Authorize]` attributes on all protected queries
- ✅ Role-based access control (Admin vs User)
- ✅ Data filtering at database level
- ✅ Users cannot access other users' data

### Frontend Protection

- ✅ Protected routes redirect unauthenticated users
- ✅ Admin routes blocked for regular users
- ✅ Token automatically sent with requests
- ✅ Session persists across page refresh

## Test Users

| Email                  | Password  | Role  | Owned Projects |
| ---------------------- | --------- | ----- | -------------- |
| admin@taskapp.com      | Admin123! | Admin | All (1,2,3,4)  |
| john.doe@example.com   | User123!  | User  | 1, 2           |
| jane.smith@example.com | User123!  | User  | 3, 4           |

## API Endpoints

### GraphQL Endpoint

- **URL:** http://localhost:5113/graphql
- **Method:** POST
- **Headers:**
  - `Content-Type: application/json`
  - `Authorization: Bearer <token>` (for protected queries)

### Banana Cake Pop UI

- **URL:** http://localhost:5113/graphql
- Interactive GraphQL IDE
- Schema exploration
- Query testing with headers

## Files Modified/Created

### Backend Files

- ✅ `backend/TaskManagement.API/GraphQL/Mutation.cs` - Added Login and Register
- ✅ `backend/TaskManagement.API/GraphQL/Query.cs` - Added [Authorize] and filtering
- ✅ `backend/TaskManagement.API/Program.cs` - JWT configuration
- ✅ `backend/TaskManagement.API/TaskManagement.API.csproj` - Added BCrypt.Net-Next
- ✅ `backend/TaskManagement.Infrastructure/Scripts/SeedData.sql` - BCrypt hashes

### Frontend Files

- ✅ `frontend/src/contexts/AuthContext.tsx` - Already existed
- ✅ `frontend/src/pages/LoginPage.tsx` - Already existed
- ✅ `frontend/src/pages/RegisterPage.tsx` - Already existed
- ✅ `frontend/src/components/ProtectedRoute.tsx` - Already existed
- ✅ `frontend/src/layouts/DashboardLayout.tsx` - Already existed
- ✅ `frontend/src/graphql/authMutations.ts` - Already existed
- ✅ `frontend/src/lib/apolloClient.ts` - **UPDATED** to add authLink
- ✅ `frontend/src/App.tsx` - Already configured with protected routes

### Documentation

- ✅ `docs/DATABASE_SETUP.md` - BCrypt password instructions
- ✅ `docs/BACKEND_SMOKE_TESTING.md` - Authentication testing
- ✅ `docs/AUTHENTICATION_TESTING.md` - **NEW** Frontend auth testing
- ✅ `docs/AUTHENTICATION_SUMMARY.md` - **THIS FILE**

## Key Improvements Made

### Backend

1. ✅ Installed BCrypt.Net-Next v4.0.3
2. ✅ Updated all user passwords to BCrypt hashes
3. ✅ Modified Login mutation to use BCrypt.Verify()
4. ✅ Modified Register mutation to use BCrypt.HashPassword()
5. ✅ Added [Authorize] to all protected queries
6. ✅ Implemented role-based data filtering
7. ✅ Users can only see their own data
8. ✅ Admins can see all data

### Frontend

1. ✅ **CRITICAL FIX:** Added authLink to Apollo Client (was missing!)
2. ✅ Verified AuthContext implementation
3. ✅ Verified LoginPage implementation
4. ✅ Verified RegisterPage implementation
5. ✅ Verified ProtectedRoute implementation
6. ✅ Verified DashboardLayout shows user info and logout

## Testing

See `AUTHENTICATION_TESTING.md` for complete testing procedures.

**Quick Test:**

1. Start backend: `cd backend/TaskManagement.API && dotnet run`
2. Start frontend: `cd frontend && npm run dev`
3. Navigate to http://localhost:5173
4. Login with: john.doe@example.com / User123!
5. Verify:
   - Redirected to /dashboard
   - Can see only Projects 1 and 2
   - User name displayed: "John Doe"
   - Logout button visible

## Next Steps

### Completed ✅

- Backend authentication with BCrypt
- Frontend authentication UI
- Protected routes
- Role-based access control
- Data filtering

### Remaining Work ⏳

- Admin panel page (for user management)
- Project creation functionality
- Task creation functionality
- Activity tracking
- Settings page
- Profile editing

## Notes

- Frontend was already 90% implemented, only missing authLink in Apollo Client
- Backend required complete authentication overhaul
- All test users now use BCrypt hashed passwords
- Production deployment should use HTTPS and httpOnly cookies
- Consider implementing refresh tokens for better security
- Consider adding token expiration validation

## References

- BCrypt.Net-Next: https://github.com/BcryptNet/bcrypt.net
- JWT Bearer Authentication: https://learn.microsoft.com/en-us/aspnet/core/security/authentication/
- Apollo Client Auth: https://www.apollographql.com/docs/react/networking/authentication/
- React Router Protected Routes: https://reactrouter.com/en/main/start/tutorial
