using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AutoApp;

public partial class AutoContext : DbContext
{
    public AutoContext()
    {
    }

    public AutoContext(DbContextOptions<AutoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Auto> Autos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"D:\\Class Work\\C# II\\AutoApp\\Autos.mdf\";Integrated Security=True;Connect Timeout=30;Encrypt=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Auto>(entity =>
        {
            entity.HasKey(e => e.Vin).HasName("PK__Autos__C5DF234D707FA8F9");

            entity.Property(e => e.Vin)
                .HasMaxLength(17)
                .IsFixedLength()
                .HasColumnName("VIN");
            entity.Property(e => e.Cost).HasColumnType("money");
            entity.Property(e => e.Make)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Model)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Year).HasColumnType("numeric(4, 0)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
