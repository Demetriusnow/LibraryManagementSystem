using FluentAssertions;
using Library.BLL.Services;
using Library.Core.Entities;
using Library.Core.Interfaces;
using Moq;

namespace Library.Tests.Services;

public class ReaderServiceTests
{
    [Fact]
    public async Task GetReadersAsync_ShouldReturnReadersFromRepository()
    {
        IReadOnlyCollection<Reader> readers = new[]
        {
            new Reader { Id = 1, FullName = "Alex Reader", Email = "alex@example.com" }
        };
        var repository = new Mock<IReaderRepository>();
        repository.Setup(item => item.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(readers);
        var service = new ReaderService(repository.Object);

        var result = await service.GetReadersAsync();

        result.Should().BeSameAs(readers);
    }

    [Fact]
    public async Task AddReaderAsync_WhenValid_ShouldTrimValuesAndPersistReader()
    {
        var repository = new Mock<IReaderRepository>();
        repository.Setup(item => item.AddAsync(It.IsAny<Reader>(), It.IsAny<CancellationToken>()))
            .Callback<Reader, CancellationToken>((reader, _) => reader.Id = 3)
            .Returns(Task.CompletedTask);
        var service = new ReaderService(repository.Object);

        var result = await service.AddReaderAsync(" Alex Reader ", " alex@example.com ");

        result.Should().BeEquivalentTo(new Reader
        {
            Id = 3,
            FullName = "Alex Reader",
            Email = "alex@example.com"
        });
    }

    [Fact]
    public async Task AddReaderAsync_WhenEmailIsInvalid_ShouldThrowArgumentException()
    {
        var repository = new Mock<IReaderRepository>();
        var service = new ReaderService(repository.Object);

        Func<Task> act = () => service.AddReaderAsync("Alex Reader", "invalid-email");

        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("*valid email address*");
        repository.Verify(
            item => item.AddAsync(It.IsAny<Reader>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task AddReaderAsync_WhenEmailAlreadyExists_ShouldThrowInvalidOperationException()
    {
        var repository = new Mock<IReaderRepository>();
        repository.Setup(item => item.GetByEmailAsync("alex@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Reader { Id = 1, FullName = "Existing Reader", Email = "alex@example.com" });
        var service = new ReaderService(repository.Object);

        Func<Task> act = () => service.AddReaderAsync("Alex Reader", "alex@example.com");

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*email already exists*");
        repository.Verify(
            item => item.AddAsync(It.IsAny<Reader>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Theory]
    [InlineData("", "alex@example.com")]
    [InlineData("Alex Reader", "")]
    public async Task AddReaderAsync_WhenRequiredValueIsMissing_ShouldThrowArgumentException(
        string fullName,
        string email)
    {
        var service = new ReaderService(Mock.Of<IReaderRepository>());

        Func<Task> act = () => service.AddReaderAsync(fullName, email);

        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task UpdateReaderAsync_WhenReaderExists_ShouldUpdateAndPersistReader()
    {
        var existing = new Reader { Id = 4, FullName = "Old Name", Email = "old@example.com" };
        var repository = new Mock<IReaderRepository>();
        repository.Setup(item => item.GetByIdAsync(4, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);
        repository.Setup(item => item.GetByEmailAsync("new@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync((Reader?)null);
        repository.Setup(item => item.UpdateAsync(It.IsAny<Reader>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        var service = new ReaderService(repository.Object);

        var result = await service.UpdateReaderAsync(4, "New Name", "new@example.com");

        result.Should().NotBeNull();
        result!.FullName.Should().Be("New Name");
        result.Email.Should().Be("new@example.com");
        repository.Verify(item => item.UpdateAsync(existing, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateReaderAsync_WhenEmailBelongsToAnotherReader_ShouldThrowInvalidOperationException()
    {
        var reader = new Reader { Id = 4, FullName = "Reader", Email = "old@example.com" };
        var duplicate = new Reader { Id = 8, FullName = "Another Reader", Email = "new@example.com" };
        var repository = new Mock<IReaderRepository>();
        repository.Setup(item => item.GetByIdAsync(4, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reader);
        repository.Setup(item => item.GetByEmailAsync("new@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(duplicate);
        var service = new ReaderService(repository.Object);

        Func<Task> act = () => service.UpdateReaderAsync(4, "Reader", "new@example.com");

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*email already exists*");
        repository.Verify(
            item => item.UpdateAsync(It.IsAny<Reader>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteReaderAsync_ShouldDelegateToRepository()
    {
        var repository = new Mock<IReaderRepository>();
        repository.Setup(item => item.DeleteAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        var service = new ReaderService(repository.Object);

        var result = await service.DeleteReaderAsync(5);

        result.Should().BeTrue();
        repository.Verify(item => item.DeleteAsync(5, It.IsAny<CancellationToken>()), Times.Once);
    }
}
