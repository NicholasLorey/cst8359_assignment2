using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace assignment2_lore0046.Models
{
    public class PetProfile
    {
        [Key]
        public int Id { get; set; }

        // Foreign Key
        [Display(Name = "Pet")]
        public int PetId { get; set; }

        //[Required]
        [Display(Name = "Veterinary Notes")]
        [DataType(DataType.MultilineText)]
        public string VetNotes { get; set; }

        // Navigation property - one-to-one with Pet
        [ForeignKey("PetId")]
        public Pet Pet { get; set; }
    }
}
