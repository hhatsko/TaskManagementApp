# Task Management App - Quick Start Guide

## ✅ Setup Complete!

Your full-stack application is ready to run.

## Running the Application

### 1. Start the Backend (.NET API + GraphQL)

```bash
cd backend/TaskManagement.API
dotnet run
```

The API will be available at: **http://localhost:5113**
GraphQL Playground: **http://localhost:5113/graphql**

### 2. Start the Frontend (React + TypeScript)

```bash
cd frontend
npm run dev
```

The UI will be available at: **http://localhost:5173**

## What's Already Built

### Backend ✅

- SQL Server database with 5 tables
- Sample data (3 users, 3 projects, 5 tasks)
- Entity Framework Core (database-first)
- GraphQL API with HotChocolate
- Full CRUD operations

### Frontend ✅

- React 18 + TypeScript
- Apollo Client (GraphQL)
- React Router v6
- Tailwind CSS
- Responsive layouts
- Projects and Tasks pages

## Test the App

1. Navigate to http://localhost:5173
2. Click "Get Started" to view the dashboard
3. See the list of projects from the database
4. Click "My Tasks" to see all tasks

## Sample Users in Database

- **Admin:** admin@taskapp.com
- **John Doe:** john.doe@example.com
- **Jane Smith:** jane.smith@example.com

_Note: Authentication is not yet implemented, but the data structure is ready._

## Next Steps

You can now:

- Add authentication (JWT)
- Implement drag-drop for tasks
- Add real-time updates
- Build the admin panel
- Add more features!

---

**All dependencies are free and open source!**
