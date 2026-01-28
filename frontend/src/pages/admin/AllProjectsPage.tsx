import { useGetProjectsQuery } from "../../graphql/generated/graphql";
import { Link } from "react-router-dom";

export default function AllProjectsPage() {
  const { loading, error, data } = useGetProjectsQuery();

  if (loading)
    return <div className="text-center py-8">Loading all projects...</div>;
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

  const projects = data?.projects || [];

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
              <h3
                className="text-xl font-semibold text-gray-900 truncate max-w-xs sm:max-w-md md:max-w-lg lg:max-w-2xl xl:max-w-4xl"
                title={project.name}
              >
                {project.name}
              </h3>
              <span
                className="text-xs text-gray-500 truncate max-w-[5em]"
                title={`#${project.id}`}
              >
                #{project.id}
              </span>
            </div>
            <p
              className="text-gray-600 mb-4 line-clamp-2 max-w-2xl"
              title={project.description || "No description"}
            >
              {project.description || "No description"}
            </p>
            <div className="border-t pt-3 space-y-1">
              <div
                className="text-sm text-gray-700 font-medium truncate max-w-xs"
                title={`Owner ID: ${project.ownerId}`}
              >
                👤 Owner ID:{" "}
                <span className="truncate inline-block max-w-[7em] align-bottom">
                  {project.ownerId}
                </span>
              </div>
              <div
                className="text-xs text-gray-400 truncate max-w-xs"
                title={`Created: ${new Date(project.createdAt).toLocaleDateString()}`}
              >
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
