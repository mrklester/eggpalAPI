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

    public virtual DbSet<Eggsize> Eggsizes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-ELIZER\\SQLEXPRESS;Database=eggpal;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Eggsize>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__eggsize__3214EC07CC056697");

            entity.ToTable("eggsize");

            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
