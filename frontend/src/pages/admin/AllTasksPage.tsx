import { useQuery, useMutation } from "@apollo/client";
import {
  GetTasksDocument,
  UpdateTaskStatusDocument,
  DeleteTaskDocument,
} from "../../graphql/generated/graphql";
import KanbanBoard from "../../components/KanbanBoard";

interface Task {
  id: number;
  title: string;
  status: string;
  priority: string;
  projectId: number;
}

export default function AllTasksPage() {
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

  const handleDeleteTask = async (taskId: number) => {
    try {
      await deleteTask({ variables: { id: taskId } });
    } catch {
      // Error already handled by onError callback
    }
  };

  if (loading)
    return <div className="text-center py-8">Loading all tasks...</div>;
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

  // Calculate statistics
  const todoCount = tasks.filter((t: Task) => t.status === "Todo").length;
  const inProgressCount = tasks.filter(
    (t: Task) => t.status === "InProgress",
  ).length;
  const doneCount = tasks.filter((t: Task) => t.status === "Done").length;

  return (
    <div>
      <div className="mb-6">
        <h1 className="text-3xl font-bold text-gray-800 mb-2">All Tasks</h1>
        <div className="flex space-x-4 text-sm">
          <span className="text-gray-600">
            Total: <span className="font-semibold">{tasks.length}</span> tasks
          </span>
          <span className="text-yellow-600">
            Todo: <span className="font-semibold">{todoCount}</span>
          </span>
          <span className="text-blue-600">
            In Progress:{" "}
            <span className="font-semibold">{inProgressCount}</span>
          </span>
          <span className="text-green-600">
            Done: <span className="font-semibold">{doneCount}</span>
          </span>
        </div>
      </div>

      <KanbanBoard
        tasks={tasks}
        onStatusChange={handleStatusChange}
        onDelete={handleDeleteTask}
      />

      {tasks.length === 0 && (
        <div className="text-center py-12 text-gray-500">
          No tasks in the system yet.
        </div>
      )}
    </div>
  );
}
