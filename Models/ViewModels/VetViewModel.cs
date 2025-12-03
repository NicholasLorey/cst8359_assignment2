using assignment2_lore0046.Models;

namespace assignment2_lore0046.Models.ViewModels
{
    public class VetViewModel
    {

        public IEnumerable<Pet> Pets { get; set; }
        public IEnumerable<PetProfile> PetProfiles { get; set; }
        public IEnumerable<VetDoctor> VetDoctor { get; set; }
    }
}
