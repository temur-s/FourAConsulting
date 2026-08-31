using System.Collections.Generic;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Moq;
using Xunit;
using FourAConsulting.Core.Data;
using FourAConsulting.Core.Models;
using FourAConsulting.WebForms.Pages;

namespace FourAConsulting.Tests
{
    public class WebFormsPageTests
    {
        private readonly Mock<IBookRepository> _mockRepo;

        public WebFormsPageTests()
        {
            _mockRepo = new Mock<IBookRepository>();
        }

        [Fact]
        public void IndexPage_Get_PopulatesBooksProperty()
        {
            // Arrange
            var books = new List<Book> { new Book { Id = 1, Title = "C# in Depth", Author = "Jon Skeet" } };
            _mockRepo.Setup(r => r.GetAll()).Returns(books);
            var pageModel = new IndexModel(_mockRepo.Object);

            // Act
            pageModel.OnGet();

            // Assert
            pageModel.Books.Should().HaveCount(1);
            pageModel.Books[0].Title.Should().Be("C# in Depth");
        }

        [Fact]
        public void BookCard_PostWithNewBook_CallsInsertAndRedirectsToIndex()
        {
            // Arrange
            var pageModel = new BookCardModel(_mockRepo.Object)
            {
                Book = new Book { Id = 0, Title = "New Book", Author = "Author" }
            };

            // Act
            var result = pageModel.OnPost();

            // Assert
            _mockRepo.Verify(r => r.Insert(It.IsAny<Book>()), Times.Once);
            var redirectResult = result.Should().BeOfType<RedirectToPageResult>().Subject;
            redirectResult.PageName.Should().Be("/Index");
        }
    }
}
