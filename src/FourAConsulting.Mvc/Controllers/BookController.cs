using Microsoft.AspNetCore.Mvc;
using FourAConsulting.Core.Models;
using FourAConsulting.Core.Data;

namespace FourAConsulting.Mvc.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookRepository _repository;

        public BookController(IBookRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Details(int id)
        {
            var book = _repository.GetById(id);
            if(book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Book());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Book book)
        {
            if(ModelState.IsValid)
            {
                _repository.Insert(book);
                return RedirectToAction("Index", "Home");
            }

            return View(book);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var book = _repository.GetById(id);
            if(book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Book book)
        {
            if(ModelState.IsValid)
            {
                _repository.Update(book);

                return RedirectToAction("Index", "Home");
            }

            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _repository.Delete(id);

            return RedirectToAction("Index", "Home");
        }
    }
}
