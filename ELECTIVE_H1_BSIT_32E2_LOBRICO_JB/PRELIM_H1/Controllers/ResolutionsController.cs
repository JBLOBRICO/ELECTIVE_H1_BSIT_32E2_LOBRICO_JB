using Microsoft.AspNetCore.Mvc;
using HolidayResolutionsApi.Models;

namespace HolidayResolutionsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResolutionsController : ControllerBase
    {
        private static readonly List<Resolution> _items = new();
        private static int _nextId = 1;

        // GET all
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_items);
        }

        // GET by ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var item = _items.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        // POST create
        [HttpPost]
        public IActionResult Create([FromBody] Resolution body)
        {
            body.Id = _nextId++;
            body.CreatedAt = DateTime.UtcNow;
            _items.Add(body);
            return CreatedAtAction(nameof(GetById), new { id = body.Id }, body);
        }

        // PUT update
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Resolution body)
        {
            var item = _items.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            item.Title = body.Title;
            item.IsDone = body.IsDone;
            item.UpdatedAt = DateTime.UtcNow;
            return Ok(item);
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var item = _items.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            _items.Remove(item);
            return NoContent();
        }
    }
}
