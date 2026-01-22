import { useQuery } from "@apollo/client";
import { GET_PROJECTS } from "../graphql/queries";
import { Link } from "react-router-dom";
import { useModal } from "../hooks/useModal";
import CreateProjectModal from "../components/modals/CreateProjectModal";

interface Project {
  id: number;
  name: string;
  description: string;
  owner: {
    firstName: string;
    lastName: string;
  };
}

export default function ProjectsPage() {
  const { loading, error, data } = useQuery(GET_PROJECTS);
  const createModal = useModal();

  if (loading)
    return <div className="text-center py-8">Loading projects...</div>;
  if (error)
    return <div className="text-red-600 py-8">Error: {error.message}</div>;

  const projects: Project[] = data?.projects || [];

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
            <h3 className="text-xl font-semibold text-gray-900 mb-2">
              {project.name}
            </h3>
            <p className="text-gray-600 mb-4">
              {project.description || "No description"}
            </p>
            <div className="text-sm text-gray-500">
              Owner: {project.owner.firstName} {project.owner.lastName}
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
