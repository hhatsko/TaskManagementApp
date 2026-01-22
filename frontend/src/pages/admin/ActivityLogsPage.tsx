import { useState } from "react";
import { useQuery } from "@apollo/client";
import { GET_ACTIVITY_LOGS } from "../../graphql/queries";

interface ActivityLog {
  id: number;
  entityType: string;
  entityId: number;
  action: string;
  userId: number | null;
  changes: string | null;
  createdAt: string;
  user: {
    id: number;
    firstName: string;
    lastName: string;
    email: string;
  } | null;
}

export default function ActivityLogsPage() {
  const [selectedType, setSelectedType] = useState<string>("");
  const [expandedIds, setExpandedIds] = useState<Set<number>>(new Set());

  const { data, loading, error, refetch } = useQuery(GET_ACTIVITY_LOGS, {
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
    return <div style={{ padding: "20px" }}>Loading activity logs...</div>;
  if (error)
    return (
      <div style={{ padding: "20px", color: "#ef4444" }}>
        Error: {error.message}
      </div>
    );

  const logs: ActivityLog[] = data?.activityLogs || [];

  return (
    <div style={{ padding: "24px", maxWidth: "1200px", margin: "0 auto" }}>
      <div style={{ marginBottom: "24px" }}>
        <h1
          style={{
            fontSize: "28px",
            fontWeight: "bold",
            marginBottom: "8px",
            color: "#f3f4f6",
          }}
        >
          Activity Log
        </h1>
        <p style={{ color: "#9ca3af" }}>
          System audit trail and activity history
        </p>
      </div>

      {/* Filter */}
      <div style={{ marginBottom: "24px" }}>
        <label
          style={{
            display: "block",
            marginBottom: "8px",
            color: "#d1d5db",
            fontWeight: "500",
          }}
        >
          Filter by Type:
        </label>
        <select
          value={selectedType}
          onChange={(e) => handleFilterChange(e.target.value)}
          style={{
            padding: "8px 12px",
            borderRadius: "6px",
            border: "1px solid #4b5563",
            backgroundColor: "#1f2937",
            color: "#f3f4f6",
            fontSize: "14px",
            cursor: "pointer",
            minWidth: "200px",
          }}
        >
          <option value="">All Types</option>
          <option value="Project">Projects</option>
          <option value="Task">Tasks</option>
          <option value="Comment">Comments</option>
          <option value="User">Users</option>
        </select>
      </div>

      {/* Activity Timeline */}
      <div
        style={{
          backgroundColor: "#1f2937",
          borderRadius: "8px",
          padding: "16px",
        }}
      >
        {logs.length === 0 ? (
          <div
            style={{ textAlign: "center", padding: "40px", color: "#9ca3af" }}
          >
            No activity logs found
          </div>
        ) : (
          <div
            style={{ display: "flex", flexDirection: "column", gap: "12px" }}
          >
            {logs.map((log) => (
              <div
                key={log.id}
                style={{
                  backgroundColor: "#111827",
                  borderRadius: "8px",
                  padding: "16px",
                  borderLeft: `4px solid ${getActionColor(log.action)}`,
                }}
              >
                {/* Header */}
                <div
                  style={{ display: "flex", alignItems: "start", gap: "12px" }}
                >
                  <span style={{ fontSize: "20px" }}>
                    {getActionIcon(log.action)}
                  </span>
                  <div style={{ flex: 1 }}>
                    <div
                      style={{
                        display: "flex",
                        alignItems: "center",
                        gap: "8px",
                        flexWrap: "wrap",
                      }}
                    >
                      <span style={{ color: "#f3f4f6", fontWeight: "500" }}>
                        {log.user
                          ? `${log.user.firstName} ${log.user.lastName}`
                          : "System"}
                      </span>
                      <span style={{ color: "#9ca3af" }}>
                        {log.action.toLowerCase()}
                      </span>
                      <span style={{ color: "#a78bfa", fontWeight: "500" }}>
                        {log.entityType}
                      </span>
                      <span style={{ color: "#9ca3af" }}>#{log.entityId}</span>
                    </div>
                    <div
                      style={{
                        color: "#6b7280",
                        fontSize: "13px",
                        marginTop: "4px",
                      }}
                    >
                      {formatTimeAgo(log.createdAt)}
                      {log.user && (
                        <span style={{ marginLeft: "12px", color: "#4b5563" }}>
                          ({log.user.email})
                        </span>
                      )}
                    </div>
                  </div>
                </div>

                {/* Details Toggle */}
                {log.changes && (
                  <div style={{ marginTop: "12px" }}>
                    <button
                      onClick={() => toggleExpand(log.id)}
                      style={{
                        backgroundColor: "#374151",
                        color: "#d1d5db",
                        border: "none",
                        padding: "6px 12px",
                        borderRadius: "4px",
                        fontSize: "13px",
                        cursor: "pointer",
                        display: "flex",
                        alignItems: "center",
                        gap: "6px",
                      }}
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
      <div
        style={{
          marginTop: "24px",
          padding: "16px",
          backgroundColor: "#1f2937",
          borderRadius: "8px",
          display: "flex",
          justifyContent: "space-between",
          alignItems: "center",
          fontSize: "14px",
          color: "#9ca3af",
        }}
      >
        <span>Total Logs: {logs.length}</span>
        <span>Auto-refreshes every 30 seconds</span>
      </div>
    </div>
  );
}
