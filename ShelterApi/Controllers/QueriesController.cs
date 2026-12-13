using ShelterApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ShelterApi.Controllers
{
    [Route("queries")]
    [ApiController]
    public class QueriesController : ControllerBase
    {
        private readonly AnimalshelterContext _context;

        public QueriesController(AnimalshelterContext context)
        {
            _context = context;
        }

        
        [HttpGet("allSheltersWithAnimals")]
        public async Task<IActionResult> AllSheltersWithAnimals()
        {
            try
            {
                var result = await _context.Shelters
                    .Include(p => p.Animals)
                    .ToListAsync();

                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = result });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }

        
        [HttpGet("allAnimalsWithShelter")]
        public async Task<IActionResult> AllAnimalsWithShelter()
        {
            try
            {
                var result = await _context.Animals
                    .Join(_context.Shelters,
                        c => c.ShelterId,
                        p => p.Id,
                        (c, p) => new { c.Name, c.Species, Shelter = p.Name })
                    .ToListAsync();

                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = result });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }

        
        [HttpGet("animalsOfShelter")]
        public async Task<IActionResult> AnimalsOfShelter([FromQuery] Guid shelterId)
        {
            try
            {
                var result = await _context.Shelters
                    .Include(p => p.Animals)
                    .Where(p => p.Id == shelterId)
                    .FirstOrDefaultAsync();

                if (result is null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen azonosítójú menhely." });
                }

                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = result });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }

        
        [HttpGet("animalCountByShelter")]
        public async Task<IActionResult> AnimalCountByShelter()
        {
            try
            {
                var result = await _context.Shelters
                    .Select(p => new { p.Name, Darab = p.Animals.Count() })
                    .OrderByDescending(x => x.Darab)
                    .ThenBy(x => x.Name)
                    .ToListAsync();

                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = result });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }
    }
}