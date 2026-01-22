import KanbanColumn from "./KanbanColumn";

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

interface KanbanBoardProps {
  tasks: Task[];
  onStatusChange: (taskId: number, newStatus: string) => void;
  onEdit?: (task: any) => void; // eslint-disable-line @typescript-eslint/no-explicit-any
  onDelete?: (taskId: number) => void;
}

export default function KanbanBoard({
  tasks,
  onStatusChange,
  onEdit,
  onDelete,
}: KanbanBoardProps) {
  // Priority order for sorting
  const priorityOrder: Record<string, number> = {
    Critical: 1,
    High: 2,
    Medium: 3,
    Low: 4,
  };

  // Sort tasks by priority within each status
  const sortByPriority = (taskList: Task[]) => {
    return [...taskList].sort((a, b) => {
      const priorityDiff =
        (priorityOrder[a.priority] || 99) - (priorityOrder[b.priority] || 99);
      if (priorityDiff !== 0) return priorityDiff;
      return a.id - b.id; // Secondary sort by ID for consistency
    });
  };

  const todoTasks = sortByPriority(
    tasks.filter((task) => task.status === "Todo"),
  );
  const inProgressTasks = sortByPriority(
    tasks.filter((task) => task.status === "InProgress"),
  );
  const doneTasks = sortByPriority(
    tasks.filter((task) => task.status === "Done"),
  );

  return (
    <div className="flex gap-6 overflow-x-auto pb-4">
      <KanbanColumn
        title="To Do"
        status="Todo"
        tasks={todoTasks}
        onStatusChange={onStatusChange}
        onEdit={onEdit}
        onDelete={onDelete}
      />
      <KanbanColumn
        title="In Progress"
        status="InProgress"
        tasks={inProgressTasks}
        onStatusChange={onStatusChange}
        onEdit={onEdit}
        onDelete={onDelete}
      />
      <KanbanColumn
        title="Done"
        status="Done"
        tasks={doneTasks}
        onStatusChange={onStatusChange}
        onEdit={onEdit}
        onDelete={onDelete}
      />
    </div>
  );
}
