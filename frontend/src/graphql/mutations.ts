import { gql } from "@apollo/client";

// Project mutations
export const CREATE_PROJECT = gql`
  mutation CreateProject($name: String!, $description: String) {
    createProject(name: $name, description: $description) {
      id
      name
      description
      ownerId
      createdAt
    }
  }
`;

export const UPDATE_PROJECT = gql`
  mutation UpdateProject($id: Int!, $name: String, $description: String) {
    updateProject(id: $id, name: $name, description: $description) {
      id
      name
      description
      updatedAt
    }
  }
`;

export const DELETE_PROJECT = gql`
  mutation DeleteProject($id: Int!) {
    deleteProject(id: $id)
  }
`;

// Task mutations
export const CREATE_TASK = gql`
  mutation CreateTask(
    $title: String!
    $description: String
    $projectId: Int!
    $status: String
    $priority: String
    $assignedToId: Int
    $dueDate: DateTime
  ) {
    createTask(
      title: $title
      description: $description
      projectId: $projectId
      status: $status
      priority: $priority
      assignedToId: $assignedToId
      dueDate: $dueDate
    ) {
      id
      title
      description
      status
      priority
      createdAt
    }
  }
`;

export const UPDATE_TASK = gql`
  mutation UpdateTask(
    $id: Int!
    $title: String
    $description: String
    $status: String
    $priority: String
    $assignedToId: Int
    $dueDate: DateTime
  ) {
    updateTask(
      id: $id
      title: $title
      description: $description
      status: $status
      priority: $priority
      assignedToId: $assignedToId
      dueDate: $dueDate
    ) {
      id
      title
      status
      priority
      updatedAt
    }
  }
`;

export const DELETE_TASK = gql`
  mutation DeleteTask($id: Int!) {
    deleteTask(id: $id)
  }
`;

// Comment mutations
export const ADD_COMMENT = gql`
  mutation AddComment($taskId: Int!, $userId: Int!, $content: String!) {
    addComment(taskId: $taskId, userId: $userId, content: $content) {
      id
      content
      createdAt
      user {
        firstName
        lastName
      }
    }
  }
`;

export const DELETE_COMMENT = gql`
  mutation DeleteComment($id: Int!) {
    deleteComment(id: $id)
  }
`;

// User mutations (Admin only)
export const CREATE_USER = gql`
  mutation CreateUser(
    $email: String!
    $password: String!
    $firstName: String!
    $lastName: String!
    $role: String!
  ) {
    createUser(
      email: $email
      password: $password
      firstName: $firstName
      lastName: $lastName
      role: $role
    ) {
      id
      email
      firstName
      lastName
      role
      createdAt
    }
  }
`;

export const UPDATE_USER = gql`
  mutation UpdateUser(
    $id: Int!
    $email: String
    $password: String
    $firstName: String
    $lastName: String
    $role: String
  ) {
    updateUser(
      id: $id
      email: $email
      password: $password
      firstName: $firstName
      lastName: $lastName
      role: $role
    ) {
      id
      email
      firstName
      lastName
      role
    }
  }
`;

export const DELETE_USER = gql`
  mutation DeleteUser($id: Int!) {
    deleteUser(id: $id)
  }
`;
