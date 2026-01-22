import { useParams, useNavigate } from "react-router-dom";
import { useQuery, useMutation } from "@apollo/client";
import { GET_PROJECT, GET_PROJECTS, GET_TASKS } from "../graphql/queries";
import { DELETE_PROJECT, UPDATE_TASK, DELETE_TASK } from "../graphql/mutations";
import { useState } from "react";
import KanbanBoard from "../components/KanbanBoard";
import EditProjectModal from "../components/modals/EditProjectModal";
import EditTaskModal from "../components/modals/EditTaskModal";
import { useModal } from "../hooks/useModal";

interface Task {
  id: number;
  title: string;
  description?: string;
  status: string;
  priority: string;
  projectId: number;
  assignedTo?: {
    firstName: string;
    lastName: string;
  };
}

export default function ProjectDetailPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const [isEditModalOpen, setIsEditModalOpen] = useState(false);
  const [showDeleteConfirm, setShowDeleteConfirm] = useState(false);
  const editTaskModal = useModal();
  const [selectedTask, setSelectedTask] = useState<Task | null>(null);

  const { data, loading, error } = useQuery(GET_PROJECT, {
    variables: { id: parseInt(id || "0") },
    skip: !id,
  });

  const { data: tasksData } = useQuery(GET_TASKS, {
    variables: { projectId: parseInt(id || "0") },
    skip: !id,
  });

  const [updateTask] = useMutation(UPDATE_TASK, {
    refetchQueries: [
      { query: GET_TASKS, variables: { projectId: parseInt(id || "0") } },
    ],
  });

  const [deleteProject, { loading: deleting }] = useMutation(DELETE_PROJECT, {
    refetchQueries: [{ query: GET_PROJECTS }],
    onCompleted: () => {
      navigate("/dashboard/projects");
    },
    onError: (err) => {
      alert(`Failed to delete project: ${err.message}`);
    },
  });

  const [deleteTask] = useMutation(DELETE_TASK, {
    refetchQueries: [
      { query: GET_TASKS, variables: { projectId: parseInt(id || "0") } },
    ],
    onError: (err) => {
      alert(`Failed to delete task: ${err.message}`);
    },
  });

  const handleDelete = async () => {
    if (!id) return;
    await deleteProject({ variables: { id: parseInt(id) } });
  };

  const handleStatusChange = async (taskId: number, newStatus: string) => {
    try {
      await updateTask({
        variables: {
          id: taskId,
          status: newStatus,
        },
      });
    } catch (err) {
      const message =
        err instanceof Error ? err.message : "Failed to update task status";
      alert(message);
    }
  };

  const handleEditTask = (task: Task) => {
    setSelectedTask(task);
    editTaskModal.open();
  };

  const handleCloseEditTask = () => {
    setSelectedTask(null);
    editTaskModal.close();
  };

  const handleDeleteTask = async (taskId: number) => {
    try {
      await deleteTask({ variables: { id: taskId } });
    } catch {
      // Error already handled by onError callback
    }
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="text-gray-500">Loading project...</div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="bg-red-50 border border-red-200 text-red-700 px-4 py-3 rounded">
        Error loading project: {error.message}
      </div>
    );
  }

  if (!data?.project) {
    return (
      <div className="bg-yellow-50 border border-yellow-200 text-yellow-700 px-4 py-3 rounded">
        Project not found
      </div>
    );
  }

  const project = data.project;
  const tasks: Task[] = tasksData?.tasks || [];

  return (
    <div className="space-y-6">
      {/* Project Header */}
      <div className="bg-white rounded-lg shadow-sm p-6">
        <div className="flex items-start justify-between">
          <div className="flex-1">
            <div className="flex items-center gap-3 mb-2">
              <h1 className="text-2xl font-bold text-gray-900">
                {project.name}
              </h1>
              <span className="px-2 py-1 text-xs font-medium bg-blue-100 text-blue-800 rounded">
                {project.tasks?.length || 0} tasks
              </span>
            </div>
            {project.description && (
              <p className="text-gray-600 mb-4">{project.description}</p>
            )}
            <div className="flex items-center gap-4 text-sm text-gray-500">
              <div className="flex items-center gap-2">
                <svg
                  className="w-4 h-4"
                  fill="none"
                  viewBox="0 0 24 24"
                  stroke="currentColor"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    strokeWidth={2}
                    d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z"
                  />
                </svg>
                <span>
                  Owner: {project.owner?.firstName} {project.owner?.lastName}
                </span>
              </div>
              <div className="flex items-center gap-2">
                <svg
                  className="w-4 h-4"
                  fill="none"
                  viewBox="0 0 24 24"
                  stroke="currentColor"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    strokeWidth={2}
                    d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z"
                  />
                </svg>
                <span>
                  Created: {new Date(project.createdAt).toLocaleDateString()}
                </span>
              </div>
            </div>
          </div>

          <div className="flex items-center gap-2">
            <button
              onClick={() => setIsEditModalOpen(true)}
              className="px-4 py-2 text-sm font-medium text-blue-600 bg-blue-50 rounded-md hover:bg-blue-100"
            >
              Edit Project
            </button>
            <button
              onClick={() => setShowDeleteConfirm(true)}
              className="px-4 py-2 text-sm font-medium text-red-600 bg-red-50 rounded-md hover:bg-red-100"
            >
              Delete
            </button>
          </div>
        </div>
      </div>

      {/* Kanban Board */}
      <div>
        <h2 className="text-lg font-semibold text-gray-900 mb-4">
          Project Tasks
        </h2>
        <KanbanBoard
          tasks={tasks}
          onStatusChange={handleStatusChange}
          onEdit={handleEditTask}
          onDelete={handleDeleteTask}
        />
      </div>

      {/* Edit Project Modal */}
      <EditProjectModal
        isOpen={isEditModalOpen}
        onClose={() => setIsEditModalOpen(false)}
        project={project}
      />

      {/* Edit Task Modal */}
      {selectedTask && (
        <EditTaskModal
          isOpen={editTaskModal.isOpen}
          onClose={handleCloseEditTask}
          task={selectedTask}
        />
      )}

      {/* Delete Confirmation Dialog */}
      {showDeleteConfirm && (
        <div className="fixed inset-0 bg-black/30 backdrop-blur-sm flex items-center justify-center z-50">
          <div className="bg-white rounded-lg shadow-xl max-w-md w-full mx-4 p-6">
            <h3 className="text-lg font-bold text-gray-900 mb-2">
              Delete Project
            </h3>
            <p className="text-gray-600 mb-6">
              Are you sure you want to delete "{project.name}"? This will also
              delete all associated tasks. This action cannot be undone.
            </p>
            <div className="flex items-center justify-end gap-3">
              <button
                onClick={() => setShowDeleteConfirm(false)}
                disabled={deleting}
                className="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-md hover:bg-gray-50"
              >
                Cancel
              </button>
              <button
                onClick={handleDelete}
                disabled={deleting}
                className="px-4 py-2 text-sm font-medium text-white bg-red-600 rounded-md hover:bg-red-700 disabled:bg-gray-400"
              >
                {deleting ? "Deleting..." : "Delete Project"}
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
