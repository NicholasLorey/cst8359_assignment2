using assignment2_lore0046.Models;

namespace assignment2_lore0046.Data
{
    public static class DbInitializer
    {
        public static void Initialize(VeterinaryDbContext context)
        {
            context.Database.EnsureCreated();

            // Check if database already has data
            if (context.VetDoctors.Any())
            {
                return; // Database has been seeded
            }

            // Seed VetDoctors (at least 3)
            var doctors = new VetDoctor[]
            {
                new VetDoctor { Name = "Dr. Sarah Johnson", Specialty = "Small Animals" },
                new VetDoctor { Name = "Dr. Michael Chen", Specialty = "Exotic Animals" },
                new VetDoctor { Name = "Dr. Emily Rodriguez", Specialty = "Large Animals" }
            };

            context.VetDoctors.AddRange(doctors);
            context.SaveChanges();

            // Seed Pets (at least 4)
            var pets = new Pet[]
            {
                new Pet { MicrochipId = "MC001234", Name = "Buddy", Species = "Dog", VetDoctorId = doctors[0].Id },
                new Pet { MicrochipId = "MC005678", Name = "Whiskers", Species = "Cat", VetDoctorId = doctors[0].Id },
                new Pet { MicrochipId = "MC009012", Name = "Polly", Species = "Parrot", VetDoctorId = doctors[1].Id },
                new Pet { MicrochipId = "MC003456", Name = "Max", Species = "Horse", VetDoctorId = doctors[2].Id }
            };

            context.Pets.AddRange(pets);
            context.SaveChanges();

            // Seed PetProfiles (matching all pets)
            var profiles = new PetProfile[]
            {
                new PetProfile
                {
                    PetId = pets[0].Id,
                    VetNotes = "Healthy golden retriever. Last checkup: 11/2024. Vaccinations up to date. Schedule dental cleaning in 6 months."
                },
                new PetProfile
                {
                    PetId = pets[1].Id,
                    VetNotes = "Indoor cat, slightly overweight. Recommend diet adjustment. No known allergies. Next checkup: 12/2024."
                },
                new PetProfile
                {
                    PetId = pets[2].Id,
                    VetNotes = "African Grey Parrot. Regular wing clipping needed. Monitor for feather plucking. Diet: pellets and fresh vegetables."
                },
                new PetProfile
                {
                    PetId = pets[3].Id,
                    VetNotes = "Thoroughbred horse. Recent hoof care completed. Requires regular exercise. Next farrier visit: 01/2025."
                }
            };

            context.PetProfiles.AddRange(profiles);
            context.SaveChanges();
        }
    }
}