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

    public virtual DbSet<Eggsize> Eggsizes { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Eggharvest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__eggharve__3214EC07BB1DAB79");

            entity.ToTable("eggharvest");

            entity.Property(e => e.Xlarge).HasColumnName("XLarge");
        });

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
