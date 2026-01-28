import { useState } from "react";
import { useQuery } from "@apollo/client";
import { GetActivityLogsDocument } from "../../graphql/generated/graphql";

interface ActivityLog {
  id: number;
  entityType: string;
  entityId: number;
  action: string;
  userId: number | null;
  changes: string | null;
  createdAt: string;
}

export default function ActivityLogsPage() {
  const [selectedType, setSelectedType] = useState<string>("");
  const [expandedIds, setExpandedIds] = useState<Set<number>>(new Set());

  const { data, loading, error, refetch } = useQuery(GetActivityLogsDocument, {
    variables: { entityType: selectedType || null },
    pollInterval: 30000, // Refresh every 30 seconds
  });

  const handleFilterChange = (type: string) => {
    setSelectedType(type);
    refetch({ entityType: type || null });
  };

  const toggleExpand = (id: number) => {
    const newExpanded = new Set(expandedIds);
    if (newExpanded.has(id)) {
      newExpanded.delete(id);
    } else {
      newExpanded.add(id);
    }
    setExpandedIds(newExpanded);
  };

  const getActionIcon = (action: string) => {
    switch (action.toLowerCase()) {
      case "created":
        return "🟢";
      case "updated":
        return "🟡";
      case "deleted":
        return "🔴";
      default:
        return "⚪";
    }
  };

  const getActionColor = (action: string) => {
    switch (action.toLowerCase()) {
      case "created":
        return "#10b981"; // green
      case "updated":
        return "#f59e0b"; // yellow
      case "deleted":
        return "#ef4444"; // red
      default:
        return "#6b7280"; // gray
    }
  };

  const formatTimeAgo = (dateString: string) => {
    const date = new Date(dateString);
    const now = new Date();
    const seconds = Math.floor((now.getTime() - date.getTime()) / 1000);

    if (seconds < 60) return "just now";
    if (seconds < 3600) return `${Math.floor(seconds / 60)} minutes ago`;
    if (seconds < 86400) return `${Math.floor(seconds / 3600)} hours ago`;
    if (seconds < 604800) return `${Math.floor(seconds / 86400)} days ago`;
    return date.toLocaleDateString();
  };

  const formatChanges = (changes: string | null) => {
    if (!changes) return null;
    try {
      const parsed = JSON.parse(changes);
      return (
        <pre
          style={{
            backgroundColor: "#1f2937",
            color: "#e5e7eb",
            padding: "12px",
            borderRadius: "6px",
            fontSize: "13px",
            overflow: "auto",
            margin: "8px 0 0 0",
          }}
        >
          {JSON.stringify(parsed, null, 2)}
        </pre>
      );
    } catch {
      return <p style={{ color: "#9ca3af", marginTop: "8px" }}>{changes}</p>;
    }
  };

  if (loading)
    return <div className="text-center py-8">Loading activity logs...</div>;
  if (error)
    return (
      <div
        className="text-center py-8 text-red-600 truncate max-w-2xl"
        title={error.message}
      >
        Error:{" "}
        <span className="truncate inline-block max-w-xs align-bottom">
          {error.message}
        </span>
      </div>
    );

  const logs: ActivityLog[] = data?.activityLogs || [];

  return (
    <div className="max-w-5xl mx-auto px-4 py-8">
      <div className="mb-6">
        <h1 className="text-3xl font-bold text-gray-800 mb-1">Activity Log</h1>
        <p className="text-gray-500">System audit trail and activity history</p>
      </div>

      {/* Filter */}
      <div className="mb-6">
        <label className="block mb-2 text-gray-700 font-medium">
          Filter by Type:
        </label>
        <select
          value={selectedType}
          onChange={(e) => handleFilterChange(e.target.value)}
          className="px-3 py-2 rounded border border-gray-400 bg-white text-gray-800 text-sm min-w-[200px] max-w-[200px] truncate"
        >
          <option value="">All Types</option>
          <option value="Project">Projects</option>
          <option value="Task">Tasks</option>
          <option value="User">Users</option>
        </select>
      </div>

      {/* Activity Timeline */}
      <div className="bg-gray-50 rounded-lg p-4">
        {logs.length === 0 ? (
          <div className="text-center py-10 text-gray-400">
            No activity logs found
          </div>
        ) : (
          <div className="flex flex-col gap-3">
            {logs.map((log) => (
              <div
                key={log.id}
                className="bg-white rounded-lg p-4 border-l-4"
                style={{ borderLeftColor: getActionColor(log.action) }}
              >
                {/* Header */}
                <div className="flex items-start gap-3">
                  <span className="text-xl">{getActionIcon(log.action)}</span>
                  <div className="flex-1">
                    <div className="flex items-center gap-2 flex-wrap max-w-xl truncate">
                      <span
                        className="text-gray-900 font-medium max-w-[21rem] truncate inline-block align-bottom"
                        title={log.userId ? `User ${log.userId}` : "System"}
                      >
                        {log.userId ? `User ${log.userId}` : "System"}
                      </span>
                      <span
                        className="text-gray-500 max-w-[16rem] truncate inline-block align-bottom"
                        title={log.action.toLowerCase()}
                      >
                        {log.action.toLowerCase()}
                      </span>
                      <span
                        className="text-purple-500 font-medium max-w-[18rem] truncate inline-block align-bottom"
                        title={log.entityType}
                      >
                        {log.entityType}
                      </span>
                      <span
                        className="text-gray-400 max-w-[16rem] truncate inline-block align-bottom"
                        title={`#${log.entityId}`}
                      >
                        #{log.entityId}
                      </span>
                    </div>
                    <div
                      className="text-xs text-gray-400 mt-1 max-w-[12.5rem] truncate"
                      title={formatTimeAgo(log.createdAt)}
                    >
                      {formatTimeAgo(log.createdAt)}
                    </div>
                  </div>
                </div>

                {/* Details Toggle */}
                {log.changes && (
                  <div className="mt-3">
                    <button
                      onClick={() => toggleExpand(log.id)}
                      className="bg-gray-100 text-gray-700 px-3 py-1 rounded text-xs font-medium flex items-center gap-1 hover:bg-gray-200"
                    >
                      {expandedIds.has(log.id) ? "▼" : "▶"} View Details
                    </button>
                    {expandedIds.has(log.id) && formatChanges(log.changes)}
                  </div>
                )}
              </div>
            ))}
          </div>
        )}
      </div>

      {/* Stats */}
      <div className="mt-6 p-4 bg-gray-50 rounded-lg flex justify-between items-center text-sm text-gray-500">
        <span>Total Logs: {logs.length}</span>
        <span>Auto-refreshes every 30 seconds</span>
      </div>
    </div>
  );
}
