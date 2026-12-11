using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace RestoranAdminPOS.Models;

public partial class RestoranVtContext : DbContext
{
    public RestoranVtContext()
    {
    }

    public RestoranVtContext(DbContextOptions<RestoranVtContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Kategoriler> Kategorilers { get; set; }

    public virtual DbSet<Masalar> Masalars { get; set; }

    public virtual DbSet<Siparisler> Siparislers { get; set; }

    public virtual DbSet<Urunler> Urunlers { get; set; }

    public virtual DbSet<Kullanicilar> Kullanicilars { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=RestoranVT;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Kategoriler>(entity =>
        {
            entity.HasKey(e => e.KategoriId).HasName("PK__Kategori__1782CC7240BC47C0");

            entity.ToTable("Kategoriler");

            entity.Property(e => e.KategoriAdi).HasMaxLength(100);
        });

        modelBuilder.Entity<Masalar>(entity =>
        {
            entity.HasKey(e => e.MasaId).HasName("PK__Masalar__9F94EBF30B5CC9A0");

            entity.ToTable("Masalar");

            entity.Property(e => e.Bolge).HasMaxLength(50);
            entity.Property(e => e.Durum).HasDefaultValue(0);
            entity.Property(e => e.MasaNo).HasMaxLength(20);
        });

        modelBuilder.Entity<Siparisler>(entity =>
        {
            entity.HasKey(e => e.SiparisId).HasName("PK__Siparisl__C3F03BFD4AD4B627");

            entity.ToTable("Siparisler");

            entity.Property(e => e.Adet).HasDefaultValue(1);
            entity.Property(e => e.Durum).HasDefaultValue(0);
            entity.Property(e => e.SiparisZamani)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Tutar).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<Urunler>(entity =>
        {
            entity.HasKey(e => e.UrunId).HasName("PK__Urunler__623D366BA368B269");

            entity.ToTable("Urunler");

            entity.Property(e => e.Aciklama).HasMaxLength(255);
            entity.Property(e => e.BirimFiyat).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UrunAdi).HasMaxLength(100);

            entity.HasOne(d => d.Kategori).WithMany(p => p.Urunlers)
                .HasForeignKey(d => d.KategoriId)
                .HasConstraintName("FK__Urunler__Kategor__4CA06362");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
