using Microsoft.EntityFrameworkCore;
using pfa__.net.Models;

namespace pfa__.net.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Piece> Pieces { get; set; }
        public DbSet<PieceType> PieceTypes { get; set; }
        public DbSet<Equipement> Equipements { get; set; }
        public DbSet<EquipementType> EquipementTypes { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PieceType>()
                .HasKey(pt => pt.id_type);

            modelBuilder.Entity<Piece>()
                .HasOne(p => p.PieceType)
                .WithMany() // ⚠️ pas de ICollection
                .HasForeignKey(p => p.type_id) 
                .HasPrincipalKey(pt => pt.id_type);
            modelBuilder.Entity<EquipementType>()
    .HasKey(et => et.id_type);

            modelBuilder.Entity<Equipement>()
                .HasOne(e => e.EquipementType)
                .WithMany()
                .HasForeignKey(e => e.type_id)
                .HasPrincipalKey(et => et.id_type)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Piece>()
                .HasMany(p => p.Equipements)
                .WithOne(e => e.Piece)
                .HasForeignKey(e => e.Id_Piece)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Piece>()
                .HasOne(p => p.PieceType)
                .WithMany(t => t.Pieces)
                .HasForeignKey(p => p.type_id)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}