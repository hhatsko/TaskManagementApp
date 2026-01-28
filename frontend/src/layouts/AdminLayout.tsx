import { Link, Outlet, useNavigate } from "react-router-dom";
import { useAuth } from "../contexts/AuthContext";

export default function AdminLayout() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate("/");
  };

  // Redirect if not admin
  if (user?.role !== "Admin") {
    navigate("/dashboard");
    return null;
  }

  return (
    <div className="min-h-screen bg-gray-100">
      <div className="flex">
        {/* Sidebar */}
        <div className="w-64 bg-gradient-to-b from-purple-700 to-purple-900 shadow-md min-h-screen">
          <div className="p-6">
            <h2 className="text-2xl font-bold text-white">Admin Panel</h2>
            <div
              className="mt-2 text-sm text-purple-200 truncate max-w-[10em]"
              title={`${user?.firstName ?? ""} ${user?.lastName ?? ""}`.trim()}
            >
              <span className="truncate inline-block max-w-[8em] align-bottom">
                {user?.firstName} {user?.lastName}
              </span>
              <span className="ml-2 px-2 py-1 bg-yellow-400 text-purple-900 text-xs rounded font-medium">
                Admin
              </span>
            </div>
          </div>
          <nav className="mt-6">
            <Link
              to="/admin"
              className="flex items-center px-6 py-3 text-white hover:bg-purple-600"
            >
              <span>📊 Dashboard</span>
            </Link>
            <Link
              to="/admin/users"
              className="flex items-center px-6 py-3 text-white hover:bg-purple-600"
            >
              <span>👥 Users</span>
            </Link>
            <Link
              to="/admin/projects"
              className="flex items-center px-6 py-3 text-white hover:bg-purple-600"
            >
              <span>📁 All Projects</span>
            </Link>
            <Link
              to="/admin/tasks"
              className="flex items-center px-6 py-3 text-white hover:bg-purple-600"
            >
              <span>📋 All Tasks</span>
            </Link>
            <Link
              to="/admin/activity"
              className="flex items-center px-6 py-3 text-white hover:bg-purple-600"
            >
              <span>📜 Activity Log</span>
            </Link>

            <div className="border-t border-purple-600 my-4"></div>

            <Link
              to="/dashboard"
              className="flex items-center px-6 py-3 text-purple-200 hover:bg-purple-600 hover:text-white"
            >
              <span>← Back to My Dashboard</span>
            </Link>
            <button
              onClick={handleLogout}
              className="flex items-center px-6 py-3 text-red-300 hover:bg-red-900 hover:text-white w-full text-left"
            >
              <span>Logout</span>
            </button>
          </nav>
        </div>

        {/* Main content */}
        <div className="flex-1">
          <div className="p-8">
            <Outlet />
          </div>
        </div>
      </div>
    </div>
  );
}
