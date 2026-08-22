using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace FileManagementApp.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<File> Files { get; set; }

    public virtual DbSet<FileHistory> FileHistories { get; set; }

    public virtual DbSet<FilePermission> FilePermissions { get; set; }

    public virtual DbSet<Group> Groups { get; set; }

    public virtual DbSet<GroupFilePermission> GroupFilePermissions { get; set; }

    public virtual DbSet<GroupMember> GroupMembers { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder){}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<File>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("files_pk");

            entity.ToTable("files");

            entity.HasIndex(e => e.StoragePath, "uq_files_storage_path").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.ChecksumSha256)
                .HasMaxLength(64)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("checksum_sha256");
            entity.Property(e => e.MimeType)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("mime_type");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.OwnerId).HasColumnName("owner_id");
            entity.Property(e => e.SizeBytes).HasColumnName("size_bytes");
            entity.Property(e => e.StoragePath)
                .HasMaxLength(512)
                .IsUnicode(false)
                .HasColumnName("storage_path");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.UploadedAt).HasColumnName("uploaded_at");
            entity.Property(e => e.Visibility).HasColumnName("visibility");

            entity.HasOne(d => d.Owner).WithMany(p => p.Files)
                .HasForeignKey(d => d.OwnerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("files_users");
        });

        modelBuilder.Entity<FileHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("file_history_pk");

            entity.ToTable("file_history");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Details)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("details");
            entity.Property(e => e.FileId).HasColumnName("file_id");
            entity.Property(e => e.OperationDate).HasColumnName("operation_date");
            entity.Property(e => e.OperationType).HasColumnName("operation_type");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.File).WithMany(p => p.FileHistories)
                .HasForeignKey(d => d.FileId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("file_history_files");

            entity.HasOne(d => d.User).WithMany(p => p.FileHistories)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("file_history_users");
        });

        modelBuilder.Entity<FilePermission>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.FileId }).HasName("file_permissions_pk");

            entity.ToTable("file_permissions");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.FileId).HasColumnName("file_id");
            entity.Property(e => e.AccessLevel).HasColumnName("access_level");
            entity.Property(e => e.GrantedAt).HasColumnName("granted_at");

            entity.HasOne(d => d.File).WithMany(p => p.FilePermissions)
                .HasForeignKey(d => d.FileId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("file_permissions_files");

            entity.HasOne(d => d.User).WithMany(p => p.FilePermissions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("file_permissions_users");
        });

        modelBuilder.Entity<Group>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("groups_pk");

            entity.ToTable("groups");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.OwnerId).HasColumnName("owner_id");

            entity.HasOne(d => d.Owner).WithMany(p => p.Groups)
                .HasForeignKey(d => d.OwnerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("groups_users");
        });

        modelBuilder.Entity<GroupFilePermission>(entity =>
        {
            entity.HasKey(e => new { e.FileId, e.GroupId }).HasName("group_file_permissions_pk");

            entity.ToTable("group_file_permissions");

            entity.Property(e => e.FileId).HasColumnName("file_id");
            entity.Property(e => e.GroupId).HasColumnName("group_id");
            entity.Property(e => e.AccessLevel).HasColumnName("access_level");
            entity.Property(e => e.GrantedAt).HasColumnName("granted_at");

            entity.HasOne(d => d.File).WithMany(p => p.GroupFilePermissions)
                .HasForeignKey(d => d.FileId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("group_file_permissions_files");

            entity.HasOne(d => d.Group).WithMany(p => p.GroupFilePermissions)
                .HasForeignKey(d => d.GroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("group_file_permissions_groups");
        });

        modelBuilder.Entity<GroupMember>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.GroupId }).HasName("group_members_pk");

            entity.ToTable("group_members");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.GroupId).HasColumnName("group_id");
            entity.Property(e => e.JoinedAt).HasColumnName("joined_at");
            entity.Property(e => e.Role).HasColumnName("role");

            entity.HasOne(d => d.Group).WithMany(p => p.GroupMembers)
                .HasForeignKey(d => d.GroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("group_members_groups");

            entity.HasOne(d => d.User).WithMany(p => p.GroupMembers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("group_members_users");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pk");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "uq_users_email").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("first_name");
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("last_name");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("password_hash");
            entity.Property(e => e.Role).HasColumnName("role");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
