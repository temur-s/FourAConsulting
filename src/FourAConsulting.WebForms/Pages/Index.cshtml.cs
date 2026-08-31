using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FourAConsulting.Core.Data;
using FourAConsulting.Core.Models;

namespace FourAConsulting.WebForms.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IBookRepository _repository;

        public IndexModel(IBookRepository repository)
        {
            _repository = repository;
        }

        public List<Book> Books { get; set; } = new();

        public void OnGet()
        {
            Books = _repository.GetAll();
        }

        public IActionResult OnPostDelete(int id)
        {
            _repository.Delete(id);
            return RedirectToPage();
        }
    }
}