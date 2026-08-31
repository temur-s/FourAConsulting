using System.Collections.Generic;
using FourAConsulting.Core.Models;

namespace FourAConsulting.Core.Data
{
    public interface IBookRepository
    {
        List<Book> GetAll();
        Book? GetById(int id);
        void Insert(Book book);
        void Update(Book book);
        void Delete(int id);
    }
}
