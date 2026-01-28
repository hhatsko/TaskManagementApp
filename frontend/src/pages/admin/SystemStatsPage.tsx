import { useQuery } from "@apollo/client";
import {
  GetUsersDocument,
  GetTasksDocument,
} from "../../graphql/generated/graphql";
import { useGetProjectsQuery } from "../../graphql/generated/graphql";

interface Task {
  id: number;
  status: string;
  priority: string;
}

interface User {
  id: number;
  firstName: string;
  lastName: string;
  role: string;
}

interface Project {
  id: number;
  ownerId: number;
}

export default function SystemStatsPage() {
  const { data: usersData } = useQuery(GetUsersDocument);
  const { data: projectsData } = useGetProjectsQuery();
  const { data: tasksData } = useQuery(GetTasksDocument);

  const users: User[] = usersData?.users || [];
  const projects: Project[] = projectsData?.projects || [];
  const tasks: Task[] = tasksData?.tasks || [];

  // Calculate statistics
  const todoCount = tasks.filter((t: Task) => t.status === "Todo").length;
  const inProgressCount = tasks.filter(
    (t: Task) => t.status === "InProgress",
  ).length;
  const doneCount = tasks.filter((t: Task) => t.status === "Done").length;

  const criticalCount = tasks.filter(
    (t: Task) => t.priority === "Critical",
  ).length;
  const highCount = tasks.filter((t: Task) => t.priority === "High").length;
  const mediumCount = tasks.filter((t: Task) => t.priority === "Medium").length;
  const lowCount = tasks.filter((t: Task) => t.priority === "Low").length;

  const adminCount = users.filter((u: User) => u.role === "Admin").length;
  const userCount = users.filter((u: User) => u.role === "User").length;

  // Calculate percentages
  const todoPercent =
    tasks.length > 0 ? Math.round((todoCount / tasks.length) * 100) : 0;
  const inProgressPercent =
    tasks.length > 0 ? Math.round((inProgressCount / tasks.length) * 100) : 0;
  const donePercent =
    tasks.length > 0 ? Math.round((doneCount / tasks.length) * 100) : 0;

  return (
    <div>
      <h1 className="text-3xl font-bold text-gray-800 mb-6">
        System Dashboard
      </h1>

      {/* Overview Cards */}
      <div className="grid grid-cols-1 md:grid-cols-3 gap-6 mb-8">
        <div className="bg-white p-6 rounded-lg shadow">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-gray-500 text-sm font-medium">Total Users</p>
              <p className="text-3xl font-bold text-gray-900">{users.length}</p>
              <p className="text-sm text-gray-600 mt-1">
                {adminCount} Admins, {userCount} Users
              </p>
            </div>
            <div className="text-4xl">👥</div>
          </div>
        </div>

        <div className="bg-white p-6 rounded-lg shadow">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-gray-500 text-sm font-medium">
                Total Projects
              </p>
              <p className="text-3xl font-bold text-gray-900">
                {projects.length}
              </p>
              <p className="text-sm text-gray-600 mt-1">Across all users</p>
            </div>
            <div className="text-4xl">📁</div>
          </div>
        </div>

        <div className="bg-white p-6 rounded-lg shadow">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-gray-500 text-sm font-medium">Total Tasks</p>
              <p className="text-3xl font-bold text-gray-900">{tasks.length}</p>
              <p className="text-sm text-gray-600 mt-1">
                {doneCount} completed
              </p>
            </div>
            <div className="text-4xl">📋</div>
          </div>
        </div>
      </div>

      {/* Task Status Breakdown */}
      <div className="bg-white p-6 rounded-lg shadow mb-8">
        <h2 className="text-xl font-bold text-gray-800 mb-4">
          Task Status Breakdown
        </h2>
        <div className="space-y-4">
          <div>
            <div className="flex justify-between mb-1">
              <span className="text-sm font-medium text-gray-700">Todo</span>
              <span className="text-sm font-medium text-gray-700">
                {todoCount} ({todoPercent}%)
              </span>
            </div>
            <div className="w-full bg-gray-200 rounded-full h-2">
              <div
                className="bg-yellow-500 h-2 rounded-full"
                style={{ width: `${todoPercent}%` }}
              ></div>
            </div>
          </div>

          <div>
            <div className="flex justify-between mb-1">
              <span className="text-sm font-medium text-gray-700">
                In Progress
              </span>
              <span className="text-sm font-medium text-gray-700">
                {inProgressCount} ({inProgressPercent}%)
              </span>
            </div>
            <div className="w-full bg-gray-200 rounded-full h-2">
              <div
                className="bg-blue-500 h-2 rounded-full"
                style={{ width: `${inProgressPercent}%` }}
              ></div>
            </div>
          </div>

          <div>
            <div className="flex justify-between mb-1">
              <span className="text-sm font-medium text-gray-700">Done</span>
              <span className="text-sm font-medium text-gray-700">
                {doneCount} ({donePercent}%)
              </span>
            </div>
            <div className="w-full bg-gray-200 rounded-full h-2">
              <div
                className="bg-green-500 h-2 rounded-full"
                style={{ width: `${donePercent}%` }}
              ></div>
            </div>
          </div>
        </div>
      </div>

      {/* Task Priority Breakdown */}
      <div className="bg-white p-6 rounded-lg shadow mb-8">
        <h2 className="text-xl font-bold text-gray-800 mb-4">
          Task Priority Breakdown
        </h2>
        <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
          <div className="text-center p-4 bg-red-50 rounded-lg">
            <p className="text-2xl font-bold text-red-600">{criticalCount}</p>
            <p className="text-sm text-gray-600">Critical</p>
          </div>
          <div className="text-center p-4 bg-orange-50 rounded-lg">
            <p className="text-2xl font-bold text-orange-600">{highCount}</p>
            <p className="text-sm text-gray-600">High</p>
          </div>
          <div className="text-center p-4 bg-yellow-50 rounded-lg">
            <p className="text-2xl font-bold text-yellow-600">{mediumCount}</p>
            <p className="text-sm text-gray-600">Medium</p>
          </div>
          <div className="text-center p-4 bg-green-50 rounded-lg">
            <p className="text-2xl font-bold text-green-600">{lowCount}</p>
            <p className="text-sm text-gray-600">Low</p>
          </div>
        </div>
      </div>

      {/* Projects by Owner */}
      <div className="bg-white p-6 rounded-lg shadow">
        <h2 className="text-xl font-bold text-gray-800 mb-4">
          Projects by Owner
        </h2>
        <div className="space-y-3">
          {users.map((user: User) => {
            const userProjects = projects.filter(
              (p: Project) => p.ownerId === user.id,
            );
            return (
              <div
                key={user.id}
                className="flex justify-between items-center py-2 border-b"
              >
                <div>
                  <span
                    className="font-medium text-gray-900 truncate max-w-xs inline-block align-bottom"
                    title={`${user.firstName} ${user.lastName}`}
                  >
                    {user.firstName} {user.lastName}
                  </span>
                  {user.role === "Admin" && (
                    <span className="ml-2 px-2 py-1 bg-purple-100 text-purple-800 text-xs rounded">
                      Admin
                    </span>
                  )}
                </div>
                <span
                  className="text-gray-600 truncate max-w-[7em] inline-block align-bottom"
                  title={`${userProjects.length} projects`}
                >
                  {userProjects.length} projects
                </span>
              </div>
            );
          })}
        </div>
      </div>
    </div>
  );
}
