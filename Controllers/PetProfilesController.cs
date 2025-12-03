using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using assignment2_lore0046.Data;
using assignment2_lore0046.Models;

namespace assignment2_lore0046.Controllers
{
    [Route("api/petprofiles")]
    [ApiController]
    public class PetProfilesController : ControllerBase
    {
        private readonly VeterinaryDbContext _context;

        public PetProfilesController(VeterinaryDbContext context)
        {
            _context = context;
        }

        // GET: api/petprofiles/5
        [HttpGet("{petId}")]
        public async Task<ActionResult<PetProfile>> GetPetProfile(int petId)
        {
            var petProfile = await _context.PetProfiles
                .FirstOrDefaultAsync(pp => pp.PetId == petId);

            if (petProfile == null)
            {
                return NotFound();
            }

            return petProfile;
        }

        // POST: api/petprofiles
        [HttpPost]
        public async Task<ActionResult<PetProfile>> PostPetProfile(PetProfile petProfile)
        {
            // Check if profile already exists for this pet
            var existingProfile = await _context.PetProfiles
                .FirstOrDefaultAsync(pp => pp.PetId == petProfile.PetId);

            if (existingProfile != null)
            {
                // Overwrite existing profile
                existingProfile.VetNotes = petProfile.VetNotes;
                await _context.SaveChangesAsync();
                return Ok(existingProfile);
            }

            // Create new profile
            _context.PetProfiles.Add(petProfile);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPetProfile), new { petId = petProfile.PetId }, petProfile);
        }

        // PUT: api/petprofiles/5
        [HttpPut("{petId}")]
        public async Task<IActionResult> PutPetProfile(int petId, PetProfile petProfile)
        {
            if (petId != petProfile.PetId)
            {
                return BadRequest();
            }

            var existingProfile = await _context.PetProfiles
                .FirstOrDefaultAsync(pp => pp.PetId == petId);

            if (existingProfile == null)
            {
                return NotFound();
            }

            existingProfile.VetNotes = petProfile.VetNotes;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/petprofiles/5
        [HttpDelete("{petId}")]
        public async Task<IActionResult> DeletePetProfile(int petId)
        {
            var petProfile = await _context.PetProfiles
                .FirstOrDefaultAsync(pp => pp.PetId == petId);

            if (petProfile == null)
            {
                return NotFound();
            }

            _context.PetProfiles.Remove(petProfile);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}