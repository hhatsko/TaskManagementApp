import { useGetProjectsQuery } from "../graphql/generated/graphql";
import { Link } from "react-router-dom";
import { useModal } from "../hooks/useModal";
import CreateProjectModal from "../components/modals/CreateProjectModal";

export default function ProjectsPage() {
  const { loading, error, data } = useGetProjectsQuery();
  const createModal = useModal();

  if (loading)
    return <div className="text-center py-8">Loading projects...</div>;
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
        <h1 className="text-3xl font-bold text-gray-900">My Projects</h1>
        <button
          onClick={createModal.open}
          className="bg-blue-600 text-white px-4 py-2 rounded-lg hover:bg-blue-700"
        >
          New Project
        </button>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        {projects.map((project) => (
          <Link
            key={project.id}
            to={`/dashboard/projects/${project.id}`}
            className="bg-white p-6 rounded-lg shadow hover:shadow-lg transition"
          >
            <h3
              className="text-xl font-semibold text-gray-900 mb-2 truncate max-w-xs sm:max-w-md md:max-w-lg lg:max-w-2xl xl:max-w-4xl"
              title={project.name}
            >
              {project.name}
            </h3>
            <p
              className="text-gray-600 mb-4 line-clamp-2 max-w-2xl"
              title={project.description || "No description"}
            >
              {project.description || "No description"}
            </p>
            <div
              className="text-sm text-gray-500 truncate max-w-xs"
              title={`Owner: ${project.owner.firstName} ${project.owner.lastName} (ID: ${project.owner.id})`}
            >
              Owner:{" "}
              <span className="truncate inline-block max-w-[7em] align-bottom">
                {project.owner.firstName} {project.owner.lastName}
              </span>{" "}
              (ID:{" "}
              <span className="truncate inline-block max-w-[5em] align-bottom">
                {project.owner.id}
              </span>
              )
            </div>
          </Link>
        ))}
      </div>

      {projects.length === 0 && (
        <div className="text-center py-12 text-gray-500">
          No projects yet. Create your first project!
        </div>
      )}

      <CreateProjectModal
        isOpen={createModal.isOpen}
        onClose={createModal.close}
      />
    </div>
  );
}
