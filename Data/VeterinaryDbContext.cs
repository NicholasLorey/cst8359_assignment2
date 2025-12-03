using assignment2_lore0046.Models;
using Microsoft.EntityFrameworkCore;

namespace assignment2_lore0046.Data
{
    public class VeterinaryDbContext : DbContext
    {
        public VeterinaryDbContext(DbContextOptions<VeterinaryDbContext> options) : base(options)
        {
        }

        public DbSet<VetDoctor> VetDoctors { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<PetProfile> PetProfiles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            ///base.OnModelCreating(modelBuilder);
            ///

            modelBuilder.Entity<Pet>().ToTable("Pets");
            modelBuilder.Entity<PetProfile>().ToTable("PetProfiles");
            modelBuilder.Entity<VetDoctor>().ToTable("VetDoctors");

            // Configure one-to-one relationship between Pet and PetProfile
            modelBuilder.Entity<Pet>()
                .HasOne(p => p.PetProfile)
                .WithOne(pp => pp.Pet)
                .HasForeignKey<PetProfile>(pp => pp.PetId);

            // Configure one-to-many relationship between VetDoctor and Pet
            modelBuilder.Entity<VetDoctor>()
                .HasMany(v => v.Pets)
                .WithOne(p => p.VetDoctor)
                .HasForeignKey(p => p.VetDoctorId);
        }
    }
}