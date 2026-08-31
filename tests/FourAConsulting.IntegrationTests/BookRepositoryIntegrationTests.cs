using System;
using System.Collections.Generic;
using System.IO;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Xunit;
using FourAConsulting.Core.Data;
using FourAConsulting.Core.Models;

namespace FourAConsulting.IntegrationTests
{
    public class BookRepositoryExplicitCleanupTests : IDisposable
    {
        private readonly IBookRepository _repository;
        private readonly List<int> _createdIds = new();

        public BookRepositoryExplicitCleanupTests()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            _repository = new BookRepository(configuration);
        }

        [Fact]
        public void StoredProcedures_FullCrudCycle_ExecutesAndCleansUp()
        {
            // 1. Insert
            var newBook = new Book
            {
                Title = $"Integration Test {Guid.NewGuid()}",
                Author = "Explicit Cleanup Author",
                PublishYear = 2026,
                Description = "Testing without TransactionScope",
                TableOfContents = "<toc><chapter number=\"1\"><title>Start</title><page>1</page></chapter></toc>"
            };

            _repository.Insert(newBook);

            // Fetch to get ID
            var inserted = _repository.GetAll().Find(b => b.Title == newBook.Title);
            inserted.Should().NotBeNull();
            _createdIds.Add(inserted!.Id);

            // 2. Select By ID
            var fetched = _repository.GetById(inserted.Id);
            fetched.Should().NotBeNull();
            fetched!.Author.Should().Be("Explicit Cleanup Author");

            // 3. Update
            fetched.Title = "Updated Title";
            _repository.Update(fetched);

            var updated = _repository.GetById(inserted.Id);
            updated!.Title.Should().Be("Updated Title");

            // 4. Delete
            _repository.Delete(inserted.Id);
            _repository.GetById(inserted.Id).Should().BeNull();

            // Remove from tracking list since it's already deleted
            _createdIds.Remove(inserted.Id);
        }

        public void Dispose()
        {
            foreach(var id in _createdIds)
            {
                try
                {
                    _repository.Delete(id);
                }
                catch
                {
                }
            }
        }
    }
}
