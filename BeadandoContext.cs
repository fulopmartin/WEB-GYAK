using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace vizprog_beadando.Modellek;

public partial class BeadandoContext : DbContext
{
    public BeadandoContext()
    {
    }

    public BeadandoContext(DbContextOptions<BeadandoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Kategoriak> Kategoriak { get; set; }

    public virtual DbSet<RaktarKeszlet> RaktarKeszlet { get; set; }

    public virtual DbSet<Termekek> Termekek { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=beadando;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Kategoriak>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Kategori__3214EC07D53C75EB");

            entity.ToTable("Kategoriak");

            entity.Property(e => e.Megnevezes).HasMaxLength(50);
        });

        modelBuilder.Entity<RaktarKeszlet>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RaktarKe__3214EC079F9A47AF");

            entity.ToTable("RaktarKeszlet");

            entity.Property(e => e.PolcHelye).HasMaxLength(20);

            entity.HasOne(d => d.Termek).WithMany(p => p.RaktarKeszlet)
                .HasForeignKey(d => d.TermekId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Keszlet_Termek");
        });

        modelBuilder.Entity<Termekek>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Termekek__3214EC071B5BD217");

            entity.ToTable("Termekek");

            entity.Property(e => e.Nev).HasMaxLength(100);

            entity.HasOne(d => d.Kategoria).WithMany(p => p.Termekeks)
                .HasForeignKey(d => d.KategoriaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Termek_Kategoria");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
