
using HelpDeskPro.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskPro.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Priority> Priorities => Set<Priority>();
    public DbSet<TicketComment> TicketComments => Set<TicketComment>();
    public DbSet<TicketStatusHistory> TicketStatusHistories => Set<TicketStatusHistory>();
    public DbSet<TicketAttachment> TicketAttachments => Set<TicketAttachment>();
    public DbSet<Notification> Notifications => Set<Notification>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("users");

            entity.HasKey(u => u.Id);

            entity.Property(u => u.Id)
                .ValueGeneratedOnAdd();

            entity.Property(u => u.Username)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(u => u.Username)
                .IsUnique();

            entity.Property(u => u.PasswordHash)
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(u => u.CreatedAt)
                .HasColumnType("datetime(6)");

            entity.Property(u => u.RoleId)
                .HasDefaultValue(3);

            entity.HasOne(u => u.Role)
                .WithMany()
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("roles");

            entity.HasKey(r => r.Id);

            entity.Property(r => r.Id)
                .ValueGeneratedOnAdd();

            entity.Property(r => r.Name)
                .HasMaxLength(50)
                .IsRequired();

            entity.HasIndex(r => r.Name)
                .IsUnique();

            entity.Property(r => r.CreatedAt)
                .HasColumnType("datetime");
        });
        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.ToTable("tickets");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Id)
            .ValueGeneratedOnAdd();
            entity.Property(t => t.Title)
            .HasMaxLength(200)
            .IsRequired();
            entity.Property(t => t.Description)
            .HasColumnType("text")
            .IsRequired();
            entity.Property(t => t.CreatedBy)
            .IsRequired();
            entity.Property(t => t.AssignedTo);

            entity.Property(t => t.CategoryId)

            .IsRequired();
            entity.Property(t => t.PriorityId)

            .IsRequired();
            entity.Property(t => t.Status)
            .HasMaxLength(30)
            .HasDefaultValue("Open")
            .IsRequired();
            entity.Property(t => t.Description)
            .HasColumnType("text")
            .IsRequired();
            entity.Property(t => t.ResolutionNotes)
            .HasColumnType("text");

            entity.Property(t => t.CreatedAt)
            .HasColumnType("datetime")
            .ValueGeneratedOnAdd();
            entity.Property(t => t.UpdatedAt)
            .HasColumnType("datetime")
            .ValueGeneratedOnAddOrUpdate();
            entity.Property(t => t.AssignedAt)
       .HasColumnType("datetime");

            entity.Property(t => t.ResolvedAt)
                .HasColumnType("datetime");

            entity.Property(t => t.ClosedAt)
                .HasColumnType("datetime");
        });


        // Category configuration
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("categories");

            entity.HasKey(c => c.Id);

            entity.Property(c => c.Id)
                .ValueGeneratedOnAdd();

            entity.Property(c => c.Name)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(c => c.Name)
                .IsUnique();

            entity.Property(c => c.Description)
                .HasMaxLength(255);

            entity.Property(c => c.IsActive)
                .HasColumnType("tinyint(1)")
                .HasDefaultValue(true)
                .IsRequired();

            entity.Property(c => c.CreatedAt)
                .HasColumnType("datetime")
                .ValueGeneratedOnAdd();
        });

        // Priority configuration
        modelBuilder.Entity<Priority>(entity =>
        {
            entity.ToTable("priorities");

            entity.HasKey(p => p.Id);

            entity.Property(p => p.Id)
                .ValueGeneratedOnAdd();

            entity.Property(p => p.Name)
                .HasMaxLength(30)
                .IsRequired();

            entity.HasIndex(p => p.Name)
                .IsUnique();

            entity.Property(p => p.Level)
                .IsRequired();

            entity.HasIndex(p => p.Level)
                .IsUnique();

            entity.Property(p => p.Description)
                .HasMaxLength(255);

            entity.Property(p => p.CreatedAt)
                .HasColumnType("datetime")
                .ValueGeneratedOnAdd();
        });
        modelBuilder.Entity<TicketComment>(entity =>
        {
            entity.ToTable("ticketcomments");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasColumnName("Id")
                .ValueGeneratedOnAdd();

            entity.Property(e => e.TicketId)
                .HasColumnName("TicketId")
                .IsRequired();

            entity.Property(e => e.UserId)
                .HasColumnName("UserId")
                .IsRequired();

            entity.Property(e => e.CommentText)
                .HasColumnName("CommentText")
                .HasColumnType("text")
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .HasColumnName("CreatedAt")
                .HasColumnType("datetime")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
        modelBuilder.Entity<TicketStatusHistory>(entity =>
        {
            entity.ToTable("ticketstatushistory");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            entity.Property(e => e.TicketId)
                .IsRequired();

            entity.Property(e => e.ChangedBy)
                .IsRequired();

            entity.Property(e => e.OldStatus)
                .HasMaxLength(30);

            entity.Property(e => e.NewStatus)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(e => e.ChangeNote)
                .HasMaxLength(500);

            entity.Property(e => e.ChangedAt)
                .HasColumnType("datetime")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
        modelBuilder.Entity<TicketAttachment>(entity =>
        {
            entity.ToTable("ticketattachments");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            entity.Property(e => e.TicketId)
                .IsRequired();

            entity.Property(e => e.UploadedBy)
                .IsRequired();

            entity.Property(e => e.FileName)
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(e => e.StoredFileName)
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(e => e.ContentType)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(e => e.FileSize)
                .HasColumnType("bigint")
                .IsRequired();

            entity.Property(e => e.FilePath)
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(e => e.UploadedAt)
                .HasColumnType("datetime")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
        modelBuilder.Entity<Notification>(entity =>
        {
            entity.ToTable("notifications");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            entity.Property(e => e.UserId)
                .IsRequired();

            entity.Property(e => e.TicketId)
                .IsRequired(false);

            entity.Property(e => e.Title)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(e => e.Message)
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(e => e.Type)
                .HasMaxLength(30)
                .HasDefaultValue("Info")
                .IsRequired();

            entity.Property(e => e.IsRead)
                .HasColumnType("tinyint(1)")
                .HasDefaultValue(false)
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(e => e.ReadAt)
                .HasColumnType("datetime")
                .IsRequired(false);
        });
    }

}
