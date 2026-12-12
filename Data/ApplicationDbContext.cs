using System;
using System.Collections.Generic;
using CampusConnect.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusConnect.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Application> Applications { get; set; }

    public virtual DbSet<ApplicationStatusHistory> ApplicationStatusHistories { get; set; }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<Login> Logins { get; set; }

    public virtual DbSet<Opportunity> Opportunities { get; set; }

    public virtual DbSet<StudentProfile> StudentProfiles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Initial Catalog=CampusConnectDB;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Application>(entity =>
        {
            entity.HasKey(e => e.ApplicationId).HasName("PK__Applicat__3BCBDCF20E61FF9E");

            entity.ToTable("Application");

            entity.HasIndex(e => new { e.StudentLoginId, e.OpportunityId }, "UQ__Applicat__16C24AA973DB24B7").IsUnique();

            entity.HasIndex(e => e.Status, "ix_app_status");

            entity.HasIndex(e => e.StudentLoginId, "ix_app_student");

            entity.Property(e => e.ApplicationId).HasColumnName("application_id");
            entity.Property(e => e.AppliedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("applied_at");
            entity.Property(e => e.CoverLetter)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("cover_letter");
            entity.Property(e => e.CvPath)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("cv_path");
            entity.Property(e => e.OpportunityId).HasColumnName("opportunity_id");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("Submitted")
                .HasColumnName("status");
            entity.Property(e => e.StudentLoginId).HasColumnName("student_login_id");
            entity.Property(e => e.WithdrawnAt)
                .HasColumnType("datetime")
                .HasColumnName("withdrawn_at");

            entity.HasOne(d => d.Opportunity).WithMany(p => p.Applications)
                .HasForeignKey(d => d.OpportunityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Applicati__oppor__4D2A7347");

            entity.HasOne(d => d.StudentLogin).WithMany(p => p.Applications)
                .HasForeignKey(d => d.StudentLoginId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Applicati__stude__4C364F0E");
        });

        modelBuilder.Entity<ApplicationStatusHistory>(entity =>
        {
            entity.HasKey(e => e.HistoryId).HasName("PK__Applicat__096AA2E9FCB7E60D");

            entity.ToTable("ApplicationStatusHistory");

            entity.Property(e => e.HistoryId).HasColumnName("history_id");
            entity.Property(e => e.ApplicationId).HasColumnName("application_id");
            entity.Property(e => e.ChangedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("changed_at");
            entity.Property(e => e.ChangedBy)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("changed_by");
            entity.Property(e => e.NewStatus)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("new_status");
            entity.Property(e => e.Note)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("note");
            entity.Property(e => e.OldStatus)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("old_status");

            entity.HasOne(d => d.Application).WithMany(p => p.ApplicationStatusHistories)
                .HasForeignKey(d => d.ApplicationId)
                .HasConstraintName("FK__Applicati__appli__51EF2864");
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.CompanyId).HasName("PK__Company__3E26723554148DB4");

            entity.ToTable("Company");

            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.ContactEmail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("contact_email");
            entity.Property(e => e.Description)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("description");
            entity.Property(e => e.IsArchived).HasColumnName("is_archived");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.VerificationNotes)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("verification_notes");
            entity.Property(e => e.Website)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("website");
        });

        modelBuilder.Entity<Login>(entity =>
        {
            entity.HasKey(e => e.PkId).HasName("PK__Login__1543595E093EBD2F");

            entity.ToTable("Login");

            entity.HasIndex(e => e.StrUserName, "UQ__Login__B26373FABA4EE412").IsUnique();

            entity.Property(e => e.PkId).HasColumnName("pk_id");
            entity.Property(e => e.StrRole)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("str_role");
            entity.Property(e => e.StrUserName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("str_user_name");
            entity.Property(e => e.StrUserPass)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("str_user_pass");
        });

        modelBuilder.Entity<Opportunity>(entity =>
        {
            entity.HasKey(e => e.OpportunityId).HasName("PK__Opportun__B975AC8A8A3C6E84");

            entity.ToTable("Opportunity");

            entity.HasIndex(e => e.Deadline, "ix_opp_deadline");

            entity.HasIndex(e => e.Status, "ix_opp_status");

            entity.HasIndex(e => e.Type, "ix_opp_type");

            entity.Property(e => e.OpportunityId).HasColumnName("opportunity_id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.Deadline)
                .HasColumnType("datetime")
                .HasColumnName("deadline");
            entity.Property(e => e.DepartmentRule)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("department_rule");
            entity.Property(e => e.Description)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("description");
            entity.Property(e => e.Location)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("location");
            entity.Property(e => e.MinCgpa)
                .HasColumnType("decimal(3, 2)")
                .HasColumnName("min_cgpa");
            entity.Property(e => e.MinSemester).HasColumnName("min_semester");
            entity.Property(e => e.Positions).HasColumnName("positions");
            entity.Property(e => e.RequiredSkills)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("required_skills");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Draft")
                .HasColumnName("status");
            entity.Property(e => e.Title)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("title");
            entity.Property(e => e.Type)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("type");

            entity.HasOne(d => d.Company).WithMany(p => p.Opportunities)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Opportuni__compa__43A1090D");
        });

        modelBuilder.Entity<StudentProfile>(entity =>
        {
            entity.HasKey(e => e.ProfileId).HasName("PK__StudentP__AEBB701FBF3E66FE");

            entity.ToTable("StudentProfile");

            entity.HasIndex(e => e.LoginId, "UQ__StudentP__C2C971DA508C5F4F").IsUnique();

            entity.Property(e => e.ProfileId).HasColumnName("profile_id");
            entity.Property(e => e.Cgpa)
                .HasColumnType("decimal(3, 2)")
                .HasColumnName("cgpa");
            entity.Property(e => e.CvPath)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("cv_path");
            entity.Property(e => e.Department)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("department");
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("full_name");
            entity.Property(e => e.LoginId).HasColumnName("login_id");
            entity.Property(e => e.Semester).HasColumnName("semester");
            entity.Property(e => e.Skills)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("skills");
            entity.Property(e => e.UniversityEmail)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("university_email");

            entity.HasOne(d => d.Login).WithOne(p => p.StudentProfile)
                .HasForeignKey<StudentProfile>(d => d.LoginId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__StudentPr__login__3CF40B7E");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
