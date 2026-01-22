import { useQuery } from "@apollo/client";
import { GET_PROJECTS } from "../../graphql/queries";
import { Link } from "react-router-dom";

interface Project {
  id: number;
  name: string;
  description: string;
  owner: {
    id: number;
    firstName: string;
    lastName: string;
    email: string;
  };
  createdAt: string;
}

export default function AllProjectsPage() {
  const { loading, error, data } = useQuery(GET_PROJECTS);

  if (loading)
    return <div className="text-center py-8">Loading all projects...</div>;
  if (error)
    return <div className="text-red-600 py-8">Error: {error.message}</div>;

  const projects: Project[] = data?.projects || [];

  return (
    <div>
      <div className="flex justify-between items-center mb-6">
        <h1 className="text-3xl font-bold text-gray-800">All Projects</h1>
        <div className="text-sm text-gray-600">
          Total: {projects.length} projects
        </div>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        {projects.map((project) => (
          <Link
            key={project.id}
            to={`/dashboard/projects/${project.id}`}
            className="bg-white p-6 rounded-lg shadow hover:shadow-lg transition border-l-4 border-purple-500"
          >
            <div className="flex justify-between items-start mb-2">
              <h3 className="text-xl font-semibold text-gray-900">
                {project.name}
              </h3>
              <span className="text-xs text-gray-500">#{project.id}</span>
            </div>
            <p className="text-gray-600 mb-4 line-clamp-2">
              {project.description || "No description"}
            </p>
            <div className="border-t pt-3 space-y-1">
              <div className="text-sm text-gray-700 font-medium">
                👤 {project.owner.firstName} {project.owner.lastName}
              </div>
              <div className="text-xs text-gray-500">{project.owner.email}</div>
              <div className="text-xs text-gray-400">
                Created: {new Date(project.createdAt).toLocaleDateString()}
              </div>
            </div>
          </Link>
        ))}
      </div>

      {projects.length === 0 && (
        <div className="text-center py-12 text-gray-500">
          No projects in the system yet.
        </div>
      )}
    </div>
  );
}
