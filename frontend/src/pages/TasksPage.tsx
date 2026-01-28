import { useState } from "react";
import { useQuery, useMutation } from "@apollo/client";
import {
  GetTasksDocument,
  UpdateTaskStatusDocument,
  DeleteTaskDocument,
} from "../graphql/generated/graphql";
import { useModal } from "../hooks/useModal";
import KanbanBoard from "../components/KanbanBoard";
import CreateTaskModal from "../components/modals/CreateTaskModal";
import EditTaskModal from "../components/modals/EditTaskModal";

interface Task {
  id: number;
  title: string;
  description?: string;
  status: string;
  priority: string;
  projectId: number;
  project: {
    name: string;
  };
  assignedTo?: {
    firstName: string;
    lastName: string;
  };
}

export default function TasksPage() {
  const { loading, error, data } = useQuery(GetTasksDocument);
  const [updateTaskStatus] = useMutation(UpdateTaskStatusDocument, {
    refetchQueries: [{ query: GetTasksDocument }],
  });

  const [deleteTask] = useMutation(DeleteTaskDocument, {
    refetchQueries: [{ query: GetTasksDocument }],
    onError: (err) => {
      alert(`Failed to delete task: ${err.message}`);
    },
  });

  const createModal = useModal();
  const editModal = useModal();
  const [selectedTask, setSelectedTask] = useState<Task | null>(null);

  if (loading) return <div className="text-center py-8">Loading tasks...</div>;
  if (error)
    return (
      <div
        className="text-red-600 py-8 truncate max-w-2xl"
        title={error.message}
      >
        Error:{" "}
        <span className="truncate inline-block max-w-xs align-bottom">
          {error.message}
        </span>
      </div>
    );

  const tasks: Task[] = data?.tasks || [];

  const handleStatusChange = async (taskId: number, newStatus: string) => {
    try {
      await updateTaskStatus({
        variables: {
          input: {
            taskId,
            newStatus,
          },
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
    editModal.open();
  };

  const handleCloseEdit = () => {
    setSelectedTask(null);
    editModal.close();
  };

  const handleDeleteTask = async (taskId: number) => {
    try {
      await deleteTask({ variables: { id: taskId } });
    } catch {
      // Error already handled by onError callback
    }
  };

  return (
    <div>
      <div className="flex justify-between items-center mb-6">
        <h1 className="text-3xl font-bold text-gray-900">My Tasks</h1>
        <button
          onClick={createModal.open}
          className="bg-blue-600 text-white px-4 py-2 rounded-lg hover:bg-blue-700"
        >
          New Task
        </button>
      </div>
      <KanbanBoard
        tasks={tasks}
        onStatusChange={handleStatusChange}
        onEdit={handleEditTask}
        onDelete={handleDeleteTask}
      />

      <CreateTaskModal
        isOpen={createModal.isOpen}
        onClose={createModal.close}
      />
      <EditTaskModal
        key={selectedTask?.id || "no-task"}
        isOpen={editModal.isOpen}
        onClose={handleCloseEdit}
        task={selectedTask}
      />
    </div>
  );
}
