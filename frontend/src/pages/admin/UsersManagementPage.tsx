import { useState } from "react";
import { useQuery } from "@apollo/client";
import {
  GetUsersDocument,
  useDeleteUserMutation,
} from "../../graphql/generated/graphql";
import CreateUserModal from "../../components/modals/CreateUserModal";
import EditUserModal from "../../components/modals/EditUserModal";
import { useModal } from "../../hooks/useModal";

interface User {
  id: number;
  email: { value: string };
  firstName: string;
  lastName: string;
  role: string;
  createdAt: string;
}

export default function UsersManagementPage() {
  const { loading, error, data, refetch } = useQuery(GetUsersDocument);
  const [deleteUser] = useDeleteUserMutation();

  const createModal = useModal();
  const editModal = useModal();

  const [selectedUser, setSelectedUser] = useState<User | null>(null);
  const [deleteConfirm, setDeleteConfirm] = useState<number | null>(null);

  const handleEdit = (user: User) => {
    setSelectedUser(user);
    editModal.open();
  };

  const handleDelete = async (id: number) => {
    try {
      await deleteUser({
        variables: { id },
      });
      setDeleteConfirm(null);
      refetch();
    } catch (err) {
      const message =
        err instanceof Error ? err.message : "Failed to delete user";
      alert(message);
    }
  };

  if (loading) return <div className="text-center py-8">Loading users...</div>;
  if (error)
    return (
      <div
        className="text-center py-8 text-red-600 truncate max-w-2xl"
        title={error.message}
      >
        Error loading users:{" "}
        <span className="truncate inline-block max-w-xs align-bottom">
          {error.message}
        </span>
      </div>
    );

  const users: User[] = data?.users || [];

  return (
    <div>
      <div className="flex justify-between items-center mb-6">
        <h1 className="text-3xl font-bold text-gray-800">Users Management</h1>
        <button
          onClick={createModal.open}
          className="bg-purple-600 text-white px-4 py-2 rounded hover:bg-purple-700"
        >
          + Create New User
        </button>
      </div>

      <div className="bg-white shadow-md rounded-lg overflow-hidden">
        <table className="min-w-full divide-y divide-gray-200">
          <thead className="bg-gray-50">
            <tr>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                ID
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Name
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Email
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Role
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Created
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                Actions
              </th>
            </tr>
          </thead>
          <tbody className="bg-white divide-y divide-gray-200">
            {users.map((user) => (
              <tr key={user.id} className="hover:bg-gray-50">
                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-900">
                  {user.id}
                </td>
                <td className="px-6 py-4 whitespace-nowrap">
                  <div
                    className="text-sm font-medium text-gray-900 truncate max-w-xs inline-block align-bottom"
                    title={`${user.firstName} ${user.lastName}`}
                  >
                    {user.firstName} {user.lastName}
                  </div>
                </td>
                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                  <span
                    className="truncate max-w-[25em] inline-block align-bottom"
                    title={user.email.value}
                  >
                    {user.email.value}
                  </span>
                </td>
                <td className="px-6 py-4 whitespace-nowrap">
                  <span
                    className={`px-2 inline-flex text-xs leading-5 font-semibold rounded-full ${
                      user.role === "Admin"
                        ? "bg-purple-100 text-purple-800"
                        : "bg-green-100 text-green-800"
                    }`}
                  >
                    <span
                      className="truncate max-w-[6em] inline-block align-bottom"
                      title={user.role}
                    >
                      {user.role}
                    </span>
                  </span>
                </td>
                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                  {new Date(user.createdAt).toLocaleDateString()}
                </td>
                <td className="px-6 py-4 whitespace-nowrap text-sm font-medium space-x-2">
                  <button
                    onClick={() => handleEdit(user)}
                    className="text-blue-600 hover:text-blue-900"
                  >
                    Edit
                  </button>
                  <button
                    onClick={() => setDeleteConfirm(user.id)}
                    className="text-red-600 hover:text-red-900"
                  >
                    Delete
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>

        {users.length === 0 && (
          <div className="text-center py-8 text-gray-500">
            No users found. Create your first user!
          </div>
        )}
      </div>

      {/* Delete Confirmation Dialog */}
      {deleteConfirm && (
        <div className="fixed inset-0 bg-black/30 backdrop-blur-sm flex items-center justify-center z-50">
          <div className="bg-white p-6 rounded-lg shadow-xl max-w-md">
            <h3 className="text-lg font-semibold mb-4">Confirm Delete</h3>
            <p className="text-gray-600 mb-6">
              Are you sure you want to delete this user? This action cannot be
              undone. All projects and tasks owned by this user will also be
              deleted.
            </p>
            <div className="flex justify-end space-x-3">
              <button
                onClick={() => setDeleteConfirm(null)}
                className="px-4 py-2 border border-gray-300 rounded hover:bg-gray-50"
              >
                Cancel
              </button>
              <button
                onClick={() => handleDelete(deleteConfirm)}
                className="px-4 py-2 bg-red-600 text-white rounded hover:bg-red-700"
              >
                Delete
              </button>
            </div>
          </div>
        </div>
      )}

      {/* Modals */}
      <CreateUserModal
        isOpen={createModal.isOpen}
        onClose={createModal.close}
        onSuccess={() => {
          createModal.close();
          refetch();
        }}
      />

      {selectedUser && (
        <EditUserModal
          key={selectedUser.id}
          isOpen={editModal.isOpen}
          onClose={() => {
            editModal.close();
            setSelectedUser(null);
          }}
          user={selectedUser}
          onSuccess={() => {
            editModal.close();
            setSelectedUser(null);
            refetch();
          }}
        />
      )}
    </div>
  );
}
