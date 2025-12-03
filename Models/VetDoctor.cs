using System.ComponentModel.DataAnnotations;

namespace assignment2_lore0046.Models
{
    public class VetDoctor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(100)]
        public string Specialty { get; set; }

        // Navigation property - one doctor can have many pets
        public ICollection<Pet> Pets { get; set; }
    }
}
