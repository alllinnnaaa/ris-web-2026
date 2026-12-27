using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Meter> Meters => Set<Meter>();
    public DbSet<RoleLookup> Roles => Set<RoleLookup>();
    public DbSet<TicketStatusLookup> TicketStatuses => Set<TicketStatusLookup>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<RoleLookup>(entity =>
        {
            entity.ToTable("roles");

            entity.HasKey(r => r.Name)
                .HasName("roles_pkey");

            entity.Property(r => r.Name)
                .HasColumnName("name")
                .HasMaxLength(30)
                .IsRequired();

            entity.HasData(
                new RoleLookup { Name = "dispatcher" },
                new RoleLookup { Name = "engineer" }
            );
        });

        modelBuilder.Entity<TicketStatusLookup>(entity =>
        {
            entity.ToTable("ticket_statuses");

            entity.HasKey(s => s.Name)
                .HasName("ticket_statuses_pkey");

            entity.Property(s => s.Name)
                .HasColumnName("name")
                .HasMaxLength(20)
                .IsRequired();

            entity.HasData(
                new TicketStatusLookup { Name = "New" },
                new TicketStatusLookup { Name = "InProgress" },
                new TicketStatusLookup { Name = "Closed" },
                new TicketStatusLookup { Name = "Cancelled" }
            );
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");

            entity.HasKey(u => u.Id)
                .HasName("users_pkey");

            entity.Property(u => u.Id)
                .HasColumnName("id")
                .UseIdentityByDefaultColumn();

            entity.Property(u => u.FullName)
                .HasColumnName("full_name")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(u => u.Email)
                .HasColumnName("email")
                .HasMaxLength(150)
                .IsRequired();

            entity.HasAlternateKey(u => u.Email)
                .HasName("users_email_key");

            entity.Property(u => u.Username)
                .HasColumnName("username")
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(u => u.PasswordHash)
                .HasColumnName("password_hash")
                .HasMaxLength(500);

            entity.Property(u => u.Role)
                .HasColumnName("role")
                .HasMaxLength(30)
                .IsRequired();

            entity.HasIndex(u => u.Username)
                .IsUnique()
                .HasDatabaseName("users_username_key");

            entity.HasOne(u => u.RoleInfo)
                .WithMany()
                .HasForeignKey(u => u.Role)
                .HasPrincipalKey(r => r.Name)
                .HasConstraintName("users_role_fkey")
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Meter>(entity =>
        {
            entity.ToTable("meters");

            entity.HasKey(m => m.Id)
                .HasName("meters_pkey");

            entity.Property(m => m.Id)
                .HasColumnName("id")
                .UseIdentityByDefaultColumn();

            entity.Property(m => m.Number)
                .HasColumnName("meter_number")
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(m => m.Address)
                .HasColumnName("address")
                .HasMaxLength(200)
                .IsRequired();

            entity.HasAlternateKey(m => m.Number)
                .HasName("meters_meter_number_key");
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.ToTable("tickets", table =>
            {
                table.HasCheckConstraint(
                    "tickets_title_check",
                    "char_length(title) BETWEEN 5 AND 80");

                table.HasCheckConstraint(
                    "tickets_description_check",
                    "char_length(description) BETWEEN 10 AND 500");

                table.HasCheckConstraint(
                    "tickets_status_check",
                    "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
            });

            entity.HasKey(t => t.Id)
                .HasName("tickets_pkey");

            entity.Property(t => t.Id)
                .HasColumnName("id")
                .UseIdentityByDefaultColumn();

            entity.Property(t => t.Number)
                .HasColumnName("number")
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(t => t.Title)
                .HasColumnName("title")
                .HasMaxLength(80)
                .IsRequired();

            entity.Property(t => t.Description)
                .HasColumnName("description")
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(t => t.MeterId)
                .HasColumnName("meter_id")
                .IsRequired();

            entity.Property(t => t.Status)
                .HasColumnName("status")
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(t => t.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .IsRequired();

            entity.Property(t => t.CreatedByUserId)
                .HasColumnName("created_by_user_id");

            entity.Property(t => t.AssigneeUserId)
                .HasColumnName("assignee_user_id");

            entity.HasAlternateKey(t => t.Number)
                .HasName("tickets_number_key");

            entity.HasIndex(t => t.Status)
                .HasDatabaseName("tickets_status_idx");

            entity.HasIndex(t => t.MeterId)
                .HasDatabaseName("tickets_meter_id_idx");

            entity.HasOne(t => t.StatusInfo)
                .WithMany()
                .HasForeignKey(t => t.Status)
                .HasPrincipalKey(s => s.Name)
                .HasConstraintName("tickets_status_fkey")
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<Meter>()
                .WithMany()
                .HasForeignKey(t => t.MeterId)
                .HasConstraintName("tickets_meter_id_fkey")
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(t => t.CreatedByUserId)
                .HasConstraintName("tickets_created_by_user_id_fkey")
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(t => t.AssigneeUserId)
                .HasConstraintName("tickets_assignee_user_id_fkey")
                .OnDelete(DeleteBehavior.NoAction);
        });
    }
}