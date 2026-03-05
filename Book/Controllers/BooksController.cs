using Microsoft.AspNetCore.Mvc;
using Book.Models;
namespace Book.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private static List<Books> books = new List<Books>
        { 
            new Books { Id = 1, Title = "Book One", Author = "Author A", Year = 1999 }, 
            new Books { Id = 2, Title = "Book Two", Author = "Author B", Year = 2005 }, 
            new Books { Id = 3, Title = "Book Three", Author = "Author C", Year = 2010 } 
        };

        [HttpGet]
        [HttpGet("{id:int}")] 
        public IActionResult GetById(int id) 
        { 
            var book = books.FirstOrDefault(b => b.Id == id); 
            if (book == null) 
                return NotFound("Book not found");
            return Ok(book); }

        public IActionResult GetAll()
        {
            return Ok(); 
        }

        [HttpGet("search")]
        public IActionResult Search([FromQuery] string? title, [FromQuery] string? author)
        {
            if (string.IsNullOrWhiteSpace(title))
                return BadRequest("Parameter 'title' is required");

            var result = books
                .Where(b => b.Title.Contains(title, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (!string.IsNullOrWhiteSpace(author))
                result = result.Where(b => b.Author.Equals(author, StringComparison.OrdinalIgnoreCase)).ToList();

            return Ok(result);
        }
        [HttpPost]
        public IActionResult Create([FromBody] Books book)
        {
            if (string.IsNullOrWhiteSpace(book.Title) || string.IsNullOrWhiteSpace(book.Author) || book.Year < 1800)
                return BadRequest("Invalid book data");

            book.Id = books.Max(b => b.Id) + 1;
            books.Add(book);

            return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] Books book)
        {
            var existing = books.FirstOrDefault(b => b.Id == id);
            if (existing == null) return NotFound();

            if (string.IsNullOrWhiteSpace(book.Title) || string.IsNullOrWhiteSpace(book.Author) || book.Year < 1800)
                return BadRequest("Invalid book data");

            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.Year = book.Year;

            return Ok(existing);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound();

            books.Remove(book);
            return NoContent();
        }


    }

}
