import { Link, Outlet, useNavigate } from "react-router-dom";
import { useAuth } from "../contexts/AuthContext";

export default function DashboardLayout() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate("/");
  };

  return (
    <div className="min-h-screen bg-gray-100">
      <div className="flex">
        {/* Sidebar */}
        <div className="w-64 bg-white shadow-md min-h-screen">
          <div className="p-6">
            <h2 className="text-2xl font-bold text-gray-800">Dashboard</h2>
            <div className="mt-2 text-sm text-gray-600">
              {user?.firstName} {user?.lastName}
              {user?.role === "Admin" && (
                <span className="ml-2 px-2 py-1 bg-purple-100 text-purple-800 text-xs rounded">
                  Admin
                </span>
              )}
            </div>
          </div>
          <nav className="mt-6">
            <Link
              to="/dashboard"
              className="flex items-center px-6 py-3 text-gray-700 hover:bg-gray-100"
            >
              <span>My Projects</span>
            </Link>
            <Link
              to="/dashboard/tasks"
              className="flex items-center px-6 py-3 text-gray-700 hover:bg-gray-100"
            >
              <span>My Tasks</span>
            </Link>
            <Link
              to="/dashboard/activity"
              className="flex items-center px-6 py-3 text-gray-700 hover:bg-gray-100"
            >
              <span>Activity</span>
            </Link>
            {user?.role === "Admin" && (
              <Link
                to="/admin"
                className="flex items-center px-6 py-3 text-purple-700 hover:bg-purple-50 font-medium"
              >
                <span>Admin Panel</span>
              </Link>
            )}
            <button
              onClick={handleLogout}
              className="flex items-center px-6 py-3 text-red-600 hover:bg-red-50 w-full text-left"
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
