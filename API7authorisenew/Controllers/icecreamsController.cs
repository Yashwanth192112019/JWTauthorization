using API7authorisenew.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API7authorisenew.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class icecreamsController : ControllerBase
    {
        private readonly context _context;

        public icecreamsController(context context)
        {
            _context = context;
        }

        // GET: api/icecreams
        [HttpGet]
        [Authorize(Roles = "User")]

        public async Task<ActionResult<IEnumerable<icecream>>> Geticecreams()
        {
            return await _context.icecreams.ToListAsync();
        }

        // GET: api/icecreams/5
        [HttpGet("{id}")]
        [Authorize(Roles = "User")]

        public async Task<ActionResult<icecream>> Geticecream(int id)
        {
            var icecream = await _context.icecreams.FindAsync(id);

            if (icecream == null)
            {
                return NotFound();
            }

            return icecream;
        }

        // PUT: api/icecreams/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Puticecream(int id, icecream icecream)
        {
            if (id != icecream.IceId)
            {
                return BadRequest();
            }

            _context.Entry(icecream).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!icecreamExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/icecreams
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        [Authorize(Roles = "Admin")]

        public async Task<ActionResult<icecream>> Posticecream(icecream icecream)
        {
            _context.icecreams.Add(icecream);
            await _context.SaveChangesAsync();

            return CreatedAtAction("Geticecream", new { id = icecream.IceId }, icecream);
        }

        // DELETE: api/icecreams/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Deleteicecream(int id)
        {
            var icecream = await _context.icecreams.FindAsync(id);
            if (icecream == null)
            {
                return NotFound();
            }

            _context.icecreams.Remove(icecream);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool icecreamExists(int id)
        {
            return _context.icecreams.Any(e => e.IceId == id);
        }
    }
}
