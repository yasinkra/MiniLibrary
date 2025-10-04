using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MiniLibrary.Models;

public partial class HssLibraryContext : DbContext
{
    public HssLibraryContext()
    {
    }

    public HssLibraryContext(DbContextOptions<HssLibraryContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Kitaplar> Kitaplars { get; set; }

    public virtual DbSet<Yazarlar> Yazarlars { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=SA108PHOCA\\SQLEXPRESS;Database=HssLibrary;User Id=sa;Password=1; TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Kitaplar>(entity =>
        {
            entity.ToTable("kitaplar");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.KitapAdi)
                .HasMaxLength(50)
                .HasColumnName("kitapAdi");
            entity.Property(e => e.YazarId).HasColumnName("yazarId");

            entity.HasOne(d => d.Yazar).WithMany(p => p.Kitaplars)
                .HasForeignKey(d => d.YazarId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_kitaplar_yazarlar");
        });

        modelBuilder.Entity<Yazarlar>(entity =>
        {
            entity.ToTable("yazarlar");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.YazarAdi)
                .HasMaxLength(50)
                .HasColumnName("yazarAdi");
            entity.Property(e => e.YazarSoyadi)
                .HasMaxLength(50)
                .HasColumnName("yazarSoyadi");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
