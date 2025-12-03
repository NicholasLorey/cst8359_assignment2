using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace assignment2_lore0046.Models
{
    public class Pet
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Microchip ID")]
        public string MicrochipId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(50)]
        public string Species { get; set; }

        // Foreign Key
        [Display(Name = "Vet Doctor")]
        public int VetDoctorId { get; set; }

        // Navigation properties
        [ForeignKey("VetDoctorId")]
        public VetDoctor VetDoctor { get; set; }

        // One-to-one relationship with PetProfile
        public PetProfile PetProfile { get; set; }
    }
}
