using Microsoft.EntityFrameworkCore;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Models
{
    public partial class TaskManagementDbContext : DbContext
    {
        public TaskManagementDbContext() { }

        public TaskManagementDbContext(DbContextOptions<TaskManagementDbContext> options)
            : base(options) { }

        public virtual DbSet<ActivityLog> ActivityLogs { get; set; }

        public virtual DbSet<Comment> Comments { get; set; }

        public virtual DbSet<Project> Projects { get; set; }

        public virtual DbSet<Domain.Entities.Task> Tasks { get; set; }

        public virtual DbSet<User> Users { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ActivityLog configuration
            modelBuilder.Entity<ActivityLog>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Activity__3214EC0777D3460B");

                entity.HasIndex(e => e.CreatedAt, "IX_ActivityLogs_CreatedAt").IsDescending();

                entity.HasIndex(
                    e => new { e.EntityType, e.EntityId },
                    "IX_ActivityLogs_EntityType_EntityId"
                );

                entity.Property(e => e.Action).HasMaxLength(50);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
                entity.Property(e => e.EntityType).HasMaxLength(100);

                // No navigation to User.ActivityLogs as it's not in Domain
                entity
                    .HasOne(d => d.User)
                    .WithMany()
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .HasConstraintName("FK_ActivityLogs_Users");
            });

            // Comment configuration
            modelBuilder.Entity<Comment>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Comments__3214EC072A80AAE9");

                entity.HasIndex(e => e.TaskId, "IX_Comments_TaskId");

                entity.HasIndex(e => e.UserId, "IX_Comments_UserId");

                entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");

                entity
                    .HasOne(d => d.Task)
                    .WithMany(p => p.Comments)
                    .HasForeignKey(d => d.TaskId)
                    .HasConstraintName("FK_Comments_Tasks");

                // No navigation to User.Comments as it's not in Domain
                entity
                    .HasOne(d => d.User)
                    .WithMany()
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Comments_Users");
            });

            // Project configuration
            modelBuilder.Entity<Project>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Projects__3214EC07513C7776");

                entity.HasIndex(e => e.OwnerId, "IX_Projects_OwnerId");

                entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
                entity.Property(e => e.Name).HasMaxLength(200);
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getutcdate())");

                entity
                    .HasOne(d => d.Owner)
                    .WithMany(p => p.OwnedProjects)
                    .HasForeignKey(d => d.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Projects_Users");
            });

            // Task configuration
            modelBuilder.Entity<Domain.Entities.Task>(entity =>
            {
                entity.ToTable("Tasks");
                entity.HasKey(e => e.Id).HasName("PK__Tasks__3214EC071328B790");

                entity.HasIndex(e => e.AssignedToId, "IX_Tasks_AssignedToId");

                entity.HasIndex(e => e.ProjectId, "IX_Tasks_ProjectId");

                entity.HasIndex(e => e.Status, "IX_Tasks_Status");

                entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");

                // Convert Priority enum to string for database storage
                entity.Property(e => e.Priority).HasConversion<string>().HasMaxLength(50);

                // Convert TaskStatus enum to string for database storage
                entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(50);

                entity.Property(e => e.Title).HasMaxLength(255);
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getutcdate())");

                entity
                    .HasOne(d => d.AssignedTo)
                    .WithMany(p => p.AssignedTasks)
                    .HasForeignKey(d => d.AssignedToId)
                    .HasConstraintName("FK_Tasks_Users");

                entity
                    .HasOne(d => d.Project)
                    .WithMany(p => p.Tasks)
                    .HasForeignKey(d => d.ProjectId)
                    .HasConstraintName("FK_Tasks_Projects");
            });

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Users__3214EC07564F243A");

                entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");

                // Store Email value object - map directly to column
                entity.OwnsOne(
                    e => e.Email,
                    builder =>
                    {
                        builder
                            .Property(v => v.Value)
                            .HasColumnName("Email")
                            .HasMaxLength(255)
                            .IsRequired();

                        // Create unique index on Email column within owned entity configuration
                        builder
                            .HasIndex(v => v.Value)
                            .IsUnique()
                            .HasDatabaseName("UQ__Users__A9D10534219EEB44");
                    }
                );

                entity.Property(e => e.FirstName).HasMaxLength(100);
                entity.Property(e => e.LastName).HasMaxLength(100);
                entity.Property(e => e.Role).HasMaxLength(50).HasDefaultValue("User");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getutcdate())");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
