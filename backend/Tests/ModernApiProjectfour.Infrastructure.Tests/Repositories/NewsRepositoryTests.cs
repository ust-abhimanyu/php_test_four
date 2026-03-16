using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ModernApiProjectfour.Domain.Entities;
using ModernApiProjectfour.Infrastructure.Data;
using ModernApiProjectfour.Infrastructure.Repositories;
using Xunit;

namespace ModernApiProjectfour.Infrastructure.Tests.Repositories
{
    public class NewsRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsNews()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                context.Database.EnsureCreated();

                var news = new News
                {
                    Newstitle = "Test News Title",
                    NewsDescription = "Test News Description",
                    PostingDate = new DateTime(2024, 1, 15)
                };

                context.News.Add(news);
                await context.SaveChangesAsync();

                var repository = new NewsRepository(context);

                // Act
                var result = await repository.GetByIdAsync(news.Id);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(news.Id, result.Id);
                Assert.Equal("Test News Title", result.Newstitle);
                Assert.Equal("Test News Description", result.NewsDescription);
                Assert.Equal(new DateTime(2024, 1, 15), result.PostingDate);
            }

            connection.Close();
        }

        [Fact]
        public async Task GetByIdAsync_WithInvalidId_ReturnsNull()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                context.Database.EnsureCreated();

                var repository = new NewsRepository(context);

                // Act
                var result = await repository.GetByIdAsync(999);

                // Assert
                Assert.Null(result);
            }

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_WithNoNews_ReturnsEmptyCollection()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                context.Database.EnsureCreated();

                var repository = new NewsRepository(context);

                // Act
                var result = await repository.GetAllAsync();

                // Assert
                Assert.NotNull(result);
                Assert.Empty(result);
            }

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_WithMultipleNews_ReturnsAllNews()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                context.Database.EnsureCreated();

                var news1 = new News
                {
                    Newstitle = "First News",
                    NewsDescription = "First Description",
                    PostingDate = new DateTime(2024, 1, 1)
                };

                var news2 = new News
                {
                    Newstitle = "Second News",
                    NewsDescription = "Second Description",
                    PostingDate = new DateTime(2024, 1, 2)
                };

                var news3 = new News
                {
                    Newstitle = "Third News",
                    NewsDescription = "Third Description",
                    PostingDate = new DateTime(2024, 1, 3)
                };

                context.News.AddRange(news1, news2, news3);
                await context.SaveChangesAsync();

                var repository = new NewsRepository(context);

                // Act
                var result = await repository.GetAllAsync();

                // Assert
                Assert.NotNull(result);
                var newsList = result.ToList();
                Assert.Equal(3, newsList.Count);
                Assert.Contains(newsList, n => n.Newstitle == "First News");
                Assert.Contains(newsList, n => n.Newstitle == "Second News");
                Assert.Contains(newsList, n => n.Newstitle == "Third News");
            }

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithValidNews_AddsNewsAndReturnsWithId()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                context.Database.EnsureCreated();

                var repository = new NewsRepository(context);

                var news = new News
                {
                    Newstitle = "New News Item",
                    NewsDescription = "New Description",
                    PostingDate = new DateTime(2024, 2, 1)
                };

                // Act
                var result = await repository.AddAsync(news);

                // Assert
                Assert.NotNull(result);
                Assert.True(result.Id > 0);
                Assert.Equal("New News Item", result.Newstitle);
                Assert.Equal("New Description", result.NewsDescription);
                Assert.Equal(new DateTime(2024, 2, 1), result.PostingDate);

                var savedNews = await context.News.FindAsync(result.Id);
                Assert.NotNull(savedNews);
                Assert.Equal("New News Item", savedNews.Newstitle);
            }

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithNullNews_ThrowsArgumentNullException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                context.Database.EnsureCreated();

                var repository = new NewsRepository(context);

                // Act & Assert
                await Assert.ThrowsAsync<ArgumentNullException>(() => repository.AddAsync(null));
            }

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithValidNews_UpdatesNewsAndReturns()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                context.Database.EnsureCreated();

                var news = new News
                {
                    Newstitle = "Original Title",
                    NewsDescription = "Original Description",
                    PostingDate = new DateTime(2024, 1, 1)
                };

                context.News.Add(news);
                await context.SaveChangesAsync();

                var repository = new NewsRepository(context);

                var updatedNews = new News
                {
                    Id = news.Id,
                    Newstitle = "Updated Title",
                    NewsDescription = "Updated Description",
                    PostingDate = new DateTime(2024, 2, 1)
                };

                // Act
                var result = await repository.UpdateAsync(updatedNews);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(news.Id, result.Id);
                Assert.Equal("Updated Title", result.Newstitle);
                Assert.Equal("Updated Description", result.NewsDescription);
                Assert.Equal(new DateTime(2024, 2, 1), result.PostingDate);

                var savedNews = await context.News.FindAsync(news.Id);
                Assert.NotNull(savedNews);
                Assert.Equal("Updated Title", savedNews.Newstitle);
                Assert.Equal("Updated Description", savedNews.NewsDescription);
            }

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithNullNews_ThrowsArgumentNullException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                context.Database.EnsureCreated();

                var repository = new NewsRepository(context);

                // Act & Assert
                await Assert.ThrowsAsync<ArgumentNullException>(() => repository.UpdateAsync(null));
            }

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistentNews_ThrowsInvalidOperationException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                context.Database.EnsureCreated();

                var repository = new NewsRepository(context);

                var nonExistentNews = new News
                {
                    Id = 999,
                    Newstitle = "Non-existent News",
                    NewsDescription = "This should fail",
                    PostingDate = DateTime.Now
                };

                // Act & Assert
                var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => repository.UpdateAsync(nonExistentNews));
                Assert.Contains("News with ID 999 not found", exception.Message);
            }

            connection.Close();
        }

        [Fact]
        public async Task DeleteAsync_WithValidId_DeletesNewsAndReturnsTrue()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                context.Database.EnsureCreated();

                var news = new News
                {
                    Newstitle = "News to Delete",
                    NewsDescription = "This will be deleted",
                    PostingDate = new DateTime(2024, 1, 1)
                };

                context.News.Add(news);
                await context.SaveChangesAsync();

                var repository = new NewsRepository(context);

                // Act
                var result = await repository.DeleteAsync(news.Id);

                // Assert
                Assert.True(result);

                var deletedNews = await context.News.FindAsync(news.Id);
                Assert.Null(deletedNews);
            }

            connection.Close();
        }

        [Fact]
        public async Task DeleteAsync_WithInvalidId_ReturnsFalse()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                context.Database.EnsureCreated();

                var repository = new NewsRepository(context);

                // Act
                var result = await repository.DeleteAsync(999);

                // Assert
                Assert.False(result);
            }

            connection.Close();
        }

        [Fact]
        public void Constructor_WithNullContext_ThrowsArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new NewsRepository(null));
        }

        [Fact]
        public async Task AddAsync_MultipleNews_AllNewsArePersisted()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                context.Database.EnsureCreated();

                var repository = new NewsRepository(context);

                var news1 = new News
                {
                    Newstitle = "First News",
                    NewsDescription = "First Description",
                    PostingDate = new DateTime(2024, 1, 1)
                };

                var news2 = new News
                {
                    Newstitle = "Second News",
                    NewsDescription = "Second Description",
                    PostingDate = new DateTime(2024, 1, 2)
                };

                // Act
                await repository.AddAsync(news1);
                await repository.AddAsync(news2);

                // Assert
                var allNews = await repository.GetAllAsync();
                var newsList = allNews.ToList();
                Assert.Equal(2, newsList.Count);
                Assert.Contains(newsList, n => n.Newstitle == "First News");
                Assert.Contains(newsList, n => n.Newstitle == "Second News");
            }

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_PartialUpdate_OnlyUpdatesSpecifiedFields()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                context.Database.EnsureCreated();

                var originalDate = new DateTime(2024, 1, 1);
                var news = new News
                {
                    Newstitle = "Original Title",
                    NewsDescription = "Original Description",
                    PostingDate = originalDate
                };

                context.News.Add(news);
                await context.SaveChangesAsync();

                var repository = new NewsRepository(context);

                var updatedNews = new News
                {
                    Id = news.Id,
                    Newstitle = "Updated Title Only",
                    NewsDescription = "Original Description",
                    PostingDate = originalDate
                };

                // Act
                var result = await repository.UpdateAsync(updatedNews);

                // Assert
                Assert.Equal("Updated Title Only", result.Newstitle);
                Assert.Equal("Original Description", result.NewsDescription);
                Assert.Equal(originalDate, result.PostingDate);
            }

            connection.Close();
        }

        [Fact]
        public async Task DeleteAsync_DeletedNews_CannotBeRetrieved()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new ApplicationDbContext(options))
            {
                context.Database.EnsureCreated();

                var news = new News
                {
                    Newstitle = "News to Delete",
                    NewsDescription = "This will be deleted",
                    PostingDate = new DateTime(2024, 1, 1)
                };

                context.News.Add(news);
                await context.SaveChangesAsync();

                var newsId = news.Id;
                var repository = new NewsRepository(context);

                // Act
                await repository.DeleteAsync(newsId);
                var retrievedNews = await repository.GetByIdAsync(newsId);

                // Assert
                Assert.Null(retrievedNews);
            }

            connection.Close();
        }
    }
}