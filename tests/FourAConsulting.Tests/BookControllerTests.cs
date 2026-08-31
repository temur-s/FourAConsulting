using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using FourAConsulting.Core.Data;
using FourAConsulting.Core.Models;
using FourAConsulting.Mvc.Controllers;

namespace FourAConsulting.Tests
{
    public class BookControllerTests
    {
        private readonly Mock<IBookRepository> _mockRepo;
        private readonly BookController _controller;

        public BookControllerTests()
        {
            _mockRepo = new Mock<IBookRepository>();
            _controller = new BookController(_mockRepo.Object);
        }

        [Fact]
        public void Details_WhenBookExists_ReturnsViewWithBook()
        {
            // Arrange
            var expectedBook = new Book { Id = 5, Title = "Domain-Driven Design", Author = "Eric Evans" };
            _mockRepo.Setup(r => r.GetById(5)).Returns(expectedBook);

            // Act
            var result = _controller.Details(5);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            viewResult.Model.Should().BeEquivalentTo(expectedBook);
        }

        [Fact]
        public void Details_WhenBookDoesNotExist_ReturnsNotFound()
        {
            // Arrange
            _mockRepo.Setup(r => r.GetById(99)).Returns((Book?)null);

            // Act
            var result = _controller.Details(99);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public void Create_ValidModel_CallsInsertAndRedirects()
        {
            // Arrange
            var newBook = new Book { Title = "Test Book", Author = "Test Author", PublishYear = 2024 };

            // Act
            var result = _controller.Create(newBook);

            // Assert
            _mockRepo.Verify(r => r.Insert(It.Is<Book>(b => b.Title == "Test Book")), Times.Once);
            var redirectResult = result.Should().BeOfType<RedirectToActionResult>().Subject;
            redirectResult.ActionName.Should().Be("Index");
            redirectResult.ControllerName.Should().Be("Home");
        }
    }
}
