using System.Collections.Generic;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using FourAConsulting.Core.Data;
using FourAConsulting.Core.Models;
using FourAConsulting.Mvc.Controllers;

namespace FourAConsulting.Tests
{
    public class HomeControllerTests
    {
        private readonly Mock<IBookRepository> _mockRepo;
        private readonly HomeController _controller;

        public HomeControllerTests()
        {
            _mockRepo = new Mock<IBookRepository>();
            _controller = new HomeController(_mockRepo.Object);
        }

        [Fact]
        public void Index_ReturnsViewResult_WithListOfBooks()
        {
            // Arrange
            var sampleBooks = new List<Book>
            {
                new Book { Id = 1, Title = "Clean Architecture", Author = "Robert C. Martin", PublishYear = 2017 },
                new Book { Id = 2, Title = "Refactoring", Author = "Martin Fowler", PublishYear = 1999 }
            };
            _mockRepo.Setup(repo => repo.GetAll()).Returns(sampleBooks);

            // Act
            var result = _controller.Index();

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<IEnumerable<Book>>().Subject;
            model.Should().HaveCount(2);
        }
    }
}
