using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FourAConsulting.Core.Data;
using FourAConsulting.Core.Models;

namespace FourAConsulting.WebForms.Pages
{
    public class DetailsModel : PageModel
    {
        private readonly IBookRepository _repository;

        public DetailsModel(IBookRepository repository)
        {
            _repository = repository;
        }

        public Book Book { get; set; } = default!;

        public IActionResult OnGet(int id)
        {
            var book = _repository.GetById(id);
            if(book == null)
            {
                return NotFound();
            }

            Book = book;

            return Page();
        }
    }
}
