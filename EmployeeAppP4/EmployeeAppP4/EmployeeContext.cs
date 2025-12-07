using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAppP4;

public partial class EmployeeContext : DbContext
{


    public EmployeeContext()
    {
    }

    public EmployeeContext(DbContextOptions<EmployeeContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Absent> Absents { get; set; }

    public virtual DbSet<Dependent> Dependents { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\Class Work\\C# II\\Employee.mdf\";Integrated Security=True;Connect Timeout=30;Encrypt=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Absent>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.Absdate });

            entity.ToTable("Absent");

            entity.Property(e => e.Id)
                .HasMaxLength(10)
                .HasColumnName("id");
            entity.Property(e => e.Absdate)
                .HasColumnType("datetime")
                .HasColumnName("absdate");
            entity.Property(e => e.Excused)
                .HasMaxLength(255)
                .HasColumnName("excused");
            entity.Property(e => e.Hours).HasColumnName("hours");

            entity.HasOne(d => d.IdNavigation).WithMany(p => p.Absents)
                .HasForeignKey(d => d.Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Absent_Employee");
        });

        modelBuilder.Entity<Dependent>(entity =>
        {
            entity.HasKey(e => new { e.Empid, e.Depname });

            entity.Property(e => e.Empid)
                .HasMaxLength(10)
                .HasColumnName("empid");
            entity.Property(e => e.Depname)
                .HasMaxLength(255)
                .HasColumnName("depname");
            entity.Property(e => e.Birthday)
                .HasColumnType("datetime")
                .HasColumnName("birthday");

            entity.HasOne(d => d.Emp).WithMany(p => p.Dependents)
                .HasForeignKey(d => d.Empid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Dependents_ToTable");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("Employee");

            entity.Property(e => e.Id)
                .HasMaxLength(10)
                .HasColumnName("id");
            entity.Property(e => e.Add1)
                .HasMaxLength(100)
                .HasColumnName("add1");
            entity.Property(e => e.Add2)
                .HasMaxLength(100)
                .HasColumnName("add2");
            entity.Property(e => e.City)
                .HasMaxLength(40)
                .HasColumnName("city");
            entity.Property(e => e.Comment).HasColumnName("comment");
            entity.Property(e => e.Deptcode)
                .HasMaxLength(4)
                .HasColumnName("deptcode");
            entity.Property(e => e.Firstname)
                .HasMaxLength(40)
                .HasColumnName("firstname");
            entity.Property(e => e.Hiredate)
                .HasColumnType("datetime")
                .HasColumnName("hiredate");
            entity.Property(e => e.Jobcode)
                .HasMaxLength(6)
                .HasColumnName("jobcode");
            entity.Property(e => e.Lastname)
                .HasMaxLength(40)
                .HasColumnName("lastname");
            entity.Property(e => e.Phone)
                .HasMaxLength(24)
                .HasColumnName("phone");
            entity.Property(e => e.State)
                .HasMaxLength(4)
                .HasColumnName("state");
            entity.Property(e => e.Zip)
                .HasMaxLength(20)
                .HasColumnName("zip");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
