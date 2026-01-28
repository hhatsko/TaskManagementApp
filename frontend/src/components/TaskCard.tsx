import { useState } from "react";

interface TaskCardProps {
  task: {
    id: number;
    title: string;
    description?: string;
    priority: string;
    status: string;
    projectId: number;
    assignedToId?: number;
  };
  onStatusChange: (taskId: number, newStatus: string) => void;
  onEdit?: (task: any) => void; // eslint-disable-line @typescript-eslint/no-explicit-any
  onDelete?: (taskId: number) => void;
}

const priorityColors = {
  Low: "bg-green-100 text-green-800 border-green-200",
  Medium: "bg-yellow-100 text-yellow-800 border-yellow-200",
  High: "bg-orange-100 text-orange-800 border-orange-200",
  Critical: "bg-red-100 text-red-800 border-red-200",
};

export default function TaskCard({
  task,
  onStatusChange,
  onEdit,
  onDelete,
}: TaskCardProps) {
  const [showDeleteConfirm, setShowDeleteConfirm] = useState(false);

  const priorityClass =
    priorityColors[task.priority as keyof typeof priorityColors] ||
    "bg-gray-100 text-gray-800 border-gray-200";

  const handleStatusChange = (e: React.ChangeEvent<HTMLSelectElement>) => {
    const newStatus = e.target.value;
    if (newStatus !== task.status) {
      onStatusChange(task.id, newStatus);
    }
  };

  const handleDelete = () => {
    if (onDelete) {
      onDelete(task.id);
      setShowDeleteConfirm(false);
    }
  };

  return (
    <>
      <div className="bg-white p-4 rounded-lg shadow-sm border-2 border-gray-200 hover:shadow-md transition-all">
        <h3
          className="font-semibold text-gray-900 mb-2 truncate max-w-xs sm:max-w-md md:max-w-lg lg:max-w-2xl xl:max-w-4xl"
          title={task.title}
        >
          {task.title}
        </h3>
        {task.description && (
          <p
            className="text-sm text-gray-600 mb-3 line-clamp-2 max-w-2xl"
            title={task.description}
          >
            {task.description}
          </p>
        )}
        <div className="flex items-center justify-between mb-3">
          <span
            className={`text-xs px-2 py-1 rounded-full border ${priorityClass}`}
          >
            {task.priority}
          </span>
          {task.assignedToId && (
            <div
              className="text-xs text-gray-500 truncate max-w-[7em]"
              title={`Assigned to: ${task.assignedToId}`}
            >
              Assigned to: {task.assignedToId}
            </div>
          )}
        </div>

        {/* Status Dropdown and Action Buttons */}
        <div className="mt-3 pt-3 border-t border-gray-200 space-y-2">
          <label className="block text-xs text-gray-500 mb-1">Status:</label>
          <select
            value={task.status}
            onChange={handleStatusChange}
            className="w-full text-sm border border-gray-300 rounded px-2 py-1 focus:outline-none focus:ring-2 focus:ring-blue-500"
          >
            <option value="Todo">To Do</option>
            <option value="InProgress">In Progress</option>
            <option value="Done">Done</option>
          </select>

          <div className="flex gap-2">
            {onEdit && (
              <button
                onClick={() => onEdit(task)}
                className="flex-1 text-xs text-blue-600 hover:text-blue-800 hover:bg-blue-50 py-1 rounded transition-colors"
              >
                ✏️ Edit
              </button>
            )}
            {onDelete && (
              <button
                onClick={() => setShowDeleteConfirm(true)}
                className="flex-1 text-xs text-red-600 hover:text-red-800 hover:bg-red-50 py-1 rounded transition-colors"
              >
                🗑️ Delete
              </button>
            )}
          </div>
        </div>
      </div>

      {/* Delete Confirmation Dialog */}
      {showDeleteConfirm && (
        <div className="fixed inset-0 bg-black/30 backdrop-blur-sm flex items-center justify-center z-50">
          <div className="bg-white rounded-lg shadow-xl max-w-md w-full mx-4 p-6">
            <h3 className="text-lg font-bold text-gray-900 mb-2">
              Delete Task
            </h3>
            <p
              className="text-gray-600 mb-6 line-clamp-2 max-w-2xl"
              title={`Are you sure you want to delete "${task.title}"? This action cannot be undone.`}
            >
              Are you sure you want to delete{" "}
              <span className="truncate inline-block max-w-[10em] align-bottom">
                "{task.title}"
              </span>
              ? This action cannot be undone.
            </p>
            <div className="flex items-center justify-end gap-3">
              <button
                onClick={() => setShowDeleteConfirm(false)}
                className="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-md hover:bg-gray-50"
              >
                Cancel
              </button>
              <button
                onClick={handleDelete}
                className="px-4 py-2 text-sm font-medium text-white bg-red-600 rounded-md hover:bg-red-700"
              >
                Delete Task
              </button>
            </div>
          </div>
        </div>
      )}
    </>
  );
}
