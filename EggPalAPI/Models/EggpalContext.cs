using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EggPalAPI.Models;

public partial class EggpalContext : DbContext
{
    public EggpalContext()
    {
    }

    public EggpalContext(DbContextOptions<EggpalContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Eggharvest> Eggharvests { get; set; }

    public virtual DbSet<Eggloss> Egglosses { get; set; }

    public virtual DbSet<Eggsize> Eggsizes { get; set; }

    public virtual DbSet<Expense> Expenses { get; set; }

    public virtual DbSet<Flock> Flocks { get; set; }

    public virtual DbSet<Sale> Sales { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-ELIZER\\SQLEXPRESS;Database=eggpal;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Eggharvest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__eggharve__3214EC07BB1DAB79");

            entity.ToTable("eggharvest");

            entity.Property(e => e.Xlarge).HasColumnName("XLarge");
        });

        modelBuilder.Entity<Eggloss>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.ToTable("eggloss");

            entity.Property(e => e.EggSize)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Reason)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Eggsize>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__eggsize__3214EC07CC056697");

            entity.ToTable("eggsize");

            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Expense>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__expenses__3214EC07942E6DE7");

            entity.ToTable("expenses");

            entity.Property(e => e.Category)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Flock>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.ToTable("flock");
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__sales__3214EC2735EF3D82");

            entity.ToTable("sales");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.EggSize)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LogData).HasDefaultValueSql("(getdate())");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
