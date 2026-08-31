using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FourAConsulting.Core.Data;
using FourAConsulting.Core.Models;

namespace FourAConsulting.WebForms.Pages
{
    public class BookCardModel : PageModel
    {
        private readonly IBookRepository _repository;

        public BookCardModel(IBookRepository repository)
        {
            _repository = repository;
        }

        [BindProperty]
        public Book Book { get; set; } = new();

        public IActionResult OnGet(int? id)
        {
            if(id.HasValue)
            {
                var existing = _repository.GetById(id.Value);
                if(existing == null)
                {
                    return NotFound();
                }

                Book = existing;
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            if(!ModelState.IsValid)
            {
                return Page();
            }

            if(Book.Id == 0)
            {
                _repository.Insert(Book);
            }
            else
            {
                _repository.Update(Book);
            }

            return RedirectToPage("/Index");
        }
    }
}
