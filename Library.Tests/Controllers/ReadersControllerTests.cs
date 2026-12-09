using Library.Core.Entities;
using Library.Core.Interfaces;
using LibraryManagementSystem.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Library.Tests.Controllers;

public class ReadersControllerTests
{
    [Fact]
    public async Task GetReaders_ShouldReturnOkWithReaders()
    {
        IReadOnlyCollection<Reader> readers = new[]
        {
            new Reader { Id = 1, FullName = "Alex Reader", Email = "alex@example.com" }
        };
        var service = new Mock<IReaderService>();
        service.Setup(item => item.GetReadersAsync()).ReturnsAsync(readers);
        var controller = new ReadersController(service.Object);

        var result = await controller.GetReaders();

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Same(readers, okResult.Value);
    }

    [Fact]
    public async Task GetReaderById_WhenReaderExists_ShouldReturnOk()
    {
        var reader = new Reader { Id = 1, FullName = "Alex Reader", Email = "alex@example.com" };
        var service = new Mock<IReaderService>();
        service.Setup(item => item.GetReaderByIdAsync(1)).ReturnsAsync(reader);
        var controller = new ReadersController(service.Object);

        var result = await controller.GetReaderById(1);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Same(reader, okResult.Value);
    }

    [Fact]
    public async Task GetReaderById_WhenReaderDoesNotExist_ShouldReturnNotFound()
    {
        var service = new Mock<IReaderService>();
        service.Setup(item => item.GetReaderByIdAsync(9)).ReturnsAsync((Reader?)null);
        var controller = new ReadersController(service.Object);

        var result = await controller.GetReaderById(9);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task CreateReader_WhenValid_ShouldReturnCreatedAtAction()
    {
        var reader = new Reader { Id = 3, FullName = "Alex Reader", Email = "alex@example.com" };
        var service = new Mock<IReaderService>();
        service.Setup(item => item.AddReaderAsync("Alex Reader", "alex@example.com"))
            .ReturnsAsync(reader);
        var controller = new ReadersController(service.Object);

        var result = await controller.CreateReader(new ReaderRequest("Alex Reader", "alex@example.com"));

        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Same(reader, createdResult.Value);
    }

    [Fact]
    public async Task UpdateReader_WhenReaderDoesNotExist_ShouldReturnNotFound()
    {
        var service = new Mock<IReaderService>();
        service.Setup(item => item.UpdateReaderAsync(9, "Alex Reader", "alex@example.com"))
            .ReturnsAsync((Reader?)null);
        var controller = new ReadersController(service.Object);

        var result = await controller.UpdateReader(9, new ReaderRequest("Alex Reader", "alex@example.com"));

        Assert.IsType<NotFoundObjectResult>(result);
        service.Verify(item => item.GetReaderByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task UpdateReader_WhenReaderExists_ShouldReturnOkWithoutPreflightLookup()
    {
        var reader = new Reader { Id = 9, FullName = "Alex Reader", Email = "alex@example.com" };
        var service = new Mock<IReaderService>();
        service.Setup(item => item.UpdateReaderAsync(9, "Alex Reader", "alex@example.com"))
            .ReturnsAsync(reader);
        var controller = new ReadersController(service.Object);

        var result = await controller.UpdateReader(9, new ReaderRequest("Alex Reader", "alex@example.com"));

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Same(reader, okResult.Value);
        service.Verify(item => item.GetReaderByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task DeleteReader_WhenReaderDoesNotExist_ShouldReturnNotFound()
    {
        var service = new Mock<IReaderService>();
        service.Setup(item => item.DeleteReaderAsync(9)).ReturnsAsync(false);
        var controller = new ReadersController(service.Object);

        var result = await controller.DeleteReader(9);

        Assert.IsType<NotFoundObjectResult>(result);
        service.Verify(item => item.GetReaderByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task DeleteReader_WhenReaderExists_ShouldReturnNoContentWithoutPreflightLookup()
    {
        var service = new Mock<IReaderService>();
        service.Setup(item => item.DeleteReaderAsync(9)).ReturnsAsync(true);
        var controller = new ReadersController(service.Object);

        var result = await controller.DeleteReader(9);

        Assert.IsType<NoContentResult>(result);
        service.Verify(item => item.GetReaderByIdAsync(It.IsAny<int>()), Times.Never);
    }
}
