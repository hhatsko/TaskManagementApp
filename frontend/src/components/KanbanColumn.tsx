import TaskCard from "./TaskCard";

interface Task {
  id: number;
  title: string;
  description?: string;
  priority: string;
  status: string;
  projectId: number;
  project?: {
    name: string;
  };
  assignedTo?: {
    firstName: string;
    lastName: string;
  };
}

interface KanbanColumnProps {
  title: string;
  status: string;
  tasks: Task[];
  onStatusChange: (taskId: number, newStatus: string) => void;
  onEdit?: (task: any) => void; // eslint-disable-line @typescript-eslint/no-explicit-any
  onDelete?: (taskId: number) => void;
}

const columnColors = {
  Todo: "bg-slate-100 border-slate-300",
  InProgress: "bg-blue-100 border-blue-300",
  Done: "bg-green-100 border-green-300",
};

export default function KanbanColumn({
  title,
  status,
  tasks,
  onStatusChange,
  onEdit,
  onDelete,
}: KanbanColumnProps) {
  const columnColor =
    columnColors[status as keyof typeof columnColors] ||
    "bg-gray-100 border-gray-300";

  return (
    <div
      className={`flex-1 min-w-[300px] ${columnColor} rounded-lg border-2 p-4`}
    >
      <div className="mb-4">
        <h2 className="font-bold text-lg text-gray-800">{title}</h2>
        <span className="text-sm text-gray-600">{tasks.length} tasks</span>
      </div>
      <div className="space-y-3 min-h-[400px]">
        {tasks.map((task) => (
          <TaskCard
            key={task.id}
            task={task}
            onStatusChange={onStatusChange}
            onEdit={onEdit}
            onDelete={onDelete}
          />
        ))}
      </div>
    </div>
  );
}
