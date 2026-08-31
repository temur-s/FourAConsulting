using Microsoft.AspNetCore.Mvc;
using FourAConsulting.Core.Models;
using FourAConsulting.Core.Data;

namespace FourAConsulting.Mvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly IBookRepository _repository;

        public HomeController(IBookRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            var books = _repository.GetAll();
            return View(books);
        }
    }
}
