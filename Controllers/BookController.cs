using Microsoft.AspNetCore.Mvc;
using MyBookStore.Communication.Requests;
using MyBookStore.Communication.Responses;
using MyBookStore.Data;
using MyBookStore.Models;

namespace MyBookStore.Controllers
{
    public class BooksController : BaseController
    {
        private readonly AutoMapper.IMapper _mapper;

        public BooksController(AutoMapper.IMapper mapper)
        {
            _mapper = mapper;
        }
        [HttpGet]
        [Route("{id}")]
        [ProducesResponseType(typeof(Book), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        public IActionResult Get([FromRoute] int id)
        {
            var book = BookRepository.Books.FirstOrDefault(book => book.Id == id);

            if (book == null)
                return NotFound();

            return Ok(book);
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<Book>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        public IActionResult GetAll()
        {
            var books = BookRepository.Books;

            if (books.Count == 0) return NotFound();

            return Ok(books);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ResponseRegisterBookJson), StatusCodes.Status200OK)]
        public IActionResult RegisterBook([FromBody] RequestRegisterBookJson request)
        {
            var newBook = new Book
            {
                Id = BookRepository.Books.Count + 1,
                Title = request.Title,
                Author = request.Author,
                Gender = request.Gender,
                Price = request.Price,
                Stock = request.Stock
            };

            BookRepository.Books.Add(newBook);

            return Ok(newBook);
        }

        [HttpPut]
        [Route("{id}")]
        [ProducesResponseType(typeof(Book), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public IActionResult UpdateBook([FromRoute] int id, [FromBody] RequestRegisterBookJson request)
        {
            var book = BookRepository.Books.FirstOrDefault(book => book.Id == id);
            if (book == null) return NotFound();

            _mapper.Map(request, book);

            return Ok(book);
        }

        [HttpDelete]
        [Route("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        public IActionResult DeleteBook([FromRoute] int id)
        {
            var book = BookRepository.Books.FirstOrDefault(book => book.Id == id);

            if (book == null) return NotFound();

            BookRepository.Books.Remove(book);

            return NoContent();
        }
    }
}
