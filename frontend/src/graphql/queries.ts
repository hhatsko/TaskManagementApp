import { gql } from "@apollo/client";

// User queries
export const GET_USERS = gql`
  query GetUsers {
    users {
      id
      email
      firstName
      lastName
      role
      createdAt
    }
  }
`;

export const GET_USER = gql`
  query GetUser($id: Int!) {
    user(id: $id) {
      id
      email
      firstName
      lastName
      role
      createdAt
    }
  }
`;

// Project queries
export const GET_PROJECTS = gql`
  query GetProjects {
    projects {
      id
      name
      description
      ownerId
      createdAt
      updatedAt
      owner {
        id
        firstName
        lastName
      }
    }
  }
`;

export const GET_PROJECT = gql`
  query GetProject($id: Int!) {
    project(id: $id) {
      id
      name
      description
      ownerId
      createdAt
      updatedAt
      owner {
        id
        firstName
        lastName
      }
      tasks {
        id
        title
        status
        priority
      }
    }
  }
`;

// Task queries
export const GET_TASKS = gql`
  query GetTasks($projectId: Int) {
    tasks(projectId: $projectId) {
      id
      title
      description
      projectId
      status
      priority
      assignedToId
      dueDate
      createdAt
      updatedAt
      project {
        id
        name
      }
      assignedTo {
        id
        firstName
        lastName
      }
    }
  }
`;

export const GET_TASK = gql`
  query GetTask($id: Int!) {
    task(id: $id) {
      id
      title
      description
      projectId
      status
      priority
      assignedToId
      dueDate
      createdAt
      updatedAt
      project {
        id
        name
      }
      assignedTo {
        id
        firstName
        lastName
      }
      comments {
        id
        content
        userId
        createdAt
        user {
          firstName
          lastName
        }
      }
    }
  }
`;

// Comment queries
export const GET_COMMENTS = gql`
  query GetComments($taskId: Int) {
    comments(taskId: $taskId) {
      id
      taskId
      userId
      content
      createdAt
      user {
        id
        firstName
        lastName
      }
    }
  }
`;

// Activity Log queries
export const GET_ACTIVITY_LOGS = gql`
  query GetActivityLogs($entityType: String, $entityId: Int) {
    activityLogs(
      entityType: $entityType
      entityId: $entityId
      order: { createdAt: DESC }
    ) {
      id
      entityType
      entityId
      action
      userId
      changes
      createdAt
      user {
        id
        firstName
        lastName
        email
      }
    }
  }
`;
