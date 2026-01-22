# Authentication Testing Guide

## Overview

This document provides comprehensive testing procedures for the authentication and authorization system.

## Prerequisites

- Backend API running on http://localhost:5113
- Frontend running on http://localhost:5173
- Database seeded with test users (see DATABASE_SETUP.md)

## Test Users

### Regular User

- **Email:** john.doe@example.com
- **Password:** User123!
- **Role:** User
- **Expected Access:** Only owns Project 1 and Project 2

### Admin User

- **Email:** admin@taskapp.com
- **Password:** Admin123!
- **Role:** Admin
- **Expected Access:** Can see all projects and users

## Test Scenarios

### 1. Login Flow

#### Test 1.1: Successful Login (Regular User)

**Steps:**

1. Navigate to http://localhost:5173/login
2. Enter credentials:
   - Email: john.doe@example.com
   - Password: User123!
3. Click "Sign in"

**Expected Results:**

- ✅ Redirected to /dashboard
- ✅ User name "John Doe" displayed in sidebar
- ✅ Can see "My Projects" and "My Tasks" menu items
- ✅ NO "Admin Panel" menu item visible
- ✅ "Logout" button visible

#### Test 1.2: Successful Login (Admin)

**Steps:**

1. Navigate to http://localhost:5173/login
2. Enter credentials:
   - Email: admin@taskapp.com
   - Password: Admin123!
3. Click "Sign in"

**Expected Results:**

- ✅ Redirected to /dashboard
- ✅ User name "Admin User" displayed in sidebar
- ✅ Purple "Admin" badge displayed next to name
- ✅ "Admin Panel" menu item visible in sidebar
- ✅ "Logout" button visible

#### Test 1.3: Invalid Credentials

**Steps:**

1. Navigate to http://localhost:5173/login
2. Enter credentials:
   - Email: john.doe@example.com
   - Password: WrongPassword!
3. Click "Sign in"

**Expected Results:**

- ✅ Error message displayed: "Invalid email or password"
- ✅ Remains on login page
- ✅ No redirect occurs

### 2. Registration Flow

#### Test 2.1: Successful Registration

**Steps:**

1. Navigate to http://localhost:5173/register
2. Fill in the form:
   - First Name: Test
   - Last Name: User
   - Email: test.user@example.com
   - Password: TestPass123!
3. Click "Create account"

**Expected Results:**

- ✅ Account created successfully
- ✅ Automatically logged in
- ✅ Redirected to /dashboard
- ✅ User name "Test User" displayed
- ✅ Role is "User" (not Admin)

#### Test 2.2: Duplicate Email Registration

**Steps:**

1. Navigate to http://localhost:5173/register
2. Attempt to register with existing email:
   - Email: john.doe@example.com
   - (Other fields valid)
3. Click "Create account"

**Expected Results:**

- ✅ Error message displayed
- ✅ Registration fails
- ✅ Remains on registration page

### 3. Protected Routes

#### Test 3.1: Access Dashboard Without Login

**Steps:**

1. Ensure you're logged out (clear localStorage if needed)
2. Navigate directly to http://localhost:5173/dashboard

**Expected Results:**

- ✅ Immediately redirected to /login
- ✅ Cannot access dashboard content

#### Test 3.2: Access Tasks Page Without Login

**Steps:**

1. Ensure you're logged out
2. Navigate directly to http://localhost:5173/dashboard/tasks

**Expected Results:**

- ✅ Immediately redirected to /login
- ✅ Cannot access tasks content

### 4. Role-Based Access Control

#### Test 4.1: Regular User Data Filtering

**Steps:**

1. Login as john.doe@example.com
2. Navigate to /dashboard (Projects page)
3. Observe the projects list

**Expected Results:**

- ✅ Can see Project 1 (owned by John)
- ✅ Can see Project 2 (owned by John)
- ✅ CANNOT see Project 3 (owned by Jane)
- ✅ CANNOT see Project 4 (owned by Jane)

#### Test 4.2: Admin User Sees All Data

**Steps:**

1. Login as admin@taskapp.com
2. Navigate to /dashboard (Projects page)
3. Observe the projects list

**Expected Results:**

- ✅ Can see ALL projects (1, 2, 3, 4)
- ✅ Each project shows the correct owner name

#### Test 4.3: Admin Panel Access (Regular User)

**Steps:**

1. Login as john.doe@example.com
2. Attempt to navigate to /admin (if route exists)

**Expected Results:**

- ✅ Redirected to /dashboard
- ✅ Cannot access admin panel
- ✅ No admin menu item visible

### 5. Logout Flow

#### Test 5.1: Successful Logout

**Steps:**

1. Login as any user
2. Navigate to dashboard
3. Click "Logout" button in sidebar

**Expected Results:**

- ✅ Redirected to home page (/)
- ✅ No longer authenticated
- ✅ Attempting to access /dashboard redirects to /login
- ✅ localStorage cleared (token and user removed)

### 6. Token Persistence

#### Test 6.1: Page Refresh Maintains Session

**Steps:**

1. Login as john.doe@example.com
2. Navigate to /dashboard
3. Refresh the page (F5)

**Expected Results:**

- ✅ Remains logged in
- ✅ User name still displayed
- ✅ Projects still visible
- ✅ No redirect to login

#### Test 6.2: New Tab Maintains Session

**Steps:**

1. Login in one tab
2. Open new tab
3. Navigate to /dashboard in new tab

**Expected Results:**

- ✅ Already authenticated in new tab
- ✅ User name displayed
- ✅ Can access protected routes

### 7. GraphQL API Authorization

#### Test 7.1: Protected Query Without Token

**Steps:**

1. Open browser DevTools → Network tab
2. Logout (clear token)
3. Manually attempt to fetch projects via GraphQL

**Expected Results:**

- ✅ GraphQL returns authorization error
- ✅ No data returned

#### Test 7.2: Protected Query With Valid Token

**Steps:**

1. Login as john.doe@example.com
2. Open browser DevTools → Network tab
3. Navigate to /dashboard
4. Observe GraphQL request for projects

**Expected Results:**

- ✅ Request includes `Authorization: Bearer <token>` header
- ✅ Returns only John's projects
- ✅ HTTP 200 status

## Browser DevTools Checks

### LocalStorage Verification

1. Open DevTools → Application → Local Storage
2. After login, verify:
   - `token` key exists with JWT value
   - `user` key exists with JSON user object

### Network Request Headers

1. Open DevTools → Network tab
2. Filter for GraphQL requests
3. Verify Authorization header:
   ```
   Authorization: Bearer eyJhbGc...
   ```

## Common Issues

### Issue: "Token is invalid or expired"

**Solution:**

- Clear localStorage
- Login again
- Verify backend JWT secret matches

### Issue: "Cannot access dashboard after login"

**Solution:**

- Check browser console for errors
- Verify Apollo Client is sending token
- Check backend logs for authorization errors

### Issue: "See other users' data"

**Solution:**

- Verify backend Query methods filter by userId
- Check [Authorize] attributes are present
- Verify JWT claims include correct role

## Automated Testing (Future)

Consider adding:

- Playwright E2E tests for critical paths
- Jest unit tests for AuthContext
- GraphQL integration tests
- Token expiration tests

## Security Checklist

- ✅ Passwords hashed with BCrypt (11 rounds)
- ✅ JWT tokens signed with secret
- ✅ Protected routes redirect to login
- ✅ Admin routes require admin role
- ✅ Users can only see their own data
- ✅ Tokens stored in localStorage (consider httpOnly cookies for production)
- ✅ HTTPS should be used in production
- ⚠️ Token expiration should be implemented
- ⚠️ Refresh token mechanism should be added

## Success Criteria

All tests should pass:

- [x] Login works for valid credentials
- [x] Login fails for invalid credentials
- [x] Registration creates new user
- [x] Protected routes require authentication
- [x] Users see only their own data
- [x] Admins see all data
- [x] Logout clears session
- [x] Token persists across page refresh
- [x] Authorization headers sent with requests

## Notes

- Test with different browsers (Chrome, Firefox, Edge)
- Test with browser private/incognito mode
- Clear cache between major changes
- Monitor backend logs during testing
