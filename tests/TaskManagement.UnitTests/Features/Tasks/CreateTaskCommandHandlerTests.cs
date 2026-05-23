using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using TaskManagement.Application.Features.Tasks.Commands.CreateTask;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.UnitTests.Features.Tasks;

public class CreateTaskCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock;
    private readonly Mock<ICurrentUserService> _currentUserMock;
    private readonly CreateTaskCommandHandler _handler;

    public CreateTaskCommandHandlerTests()
    {
        _contextMock = new Mock<IApplicationDbContext>();
        _currentUserMock = new Mock<ICurrentUserService>();
        _handler = new CreateTaskCommandHandler(_contextMock.Object, _currentUserMock.Object);
    }

    [Fact]
    public async Task Handle_ValidRequest_CreatesTaskSuccessfully()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var projectId = Guid.NewGuid();
        _currentUserMock.Setup(u => u.UserId).Returns(userId);

        var projects = new List<Project>
        {
            new() { Id = projectId, Name = "Test", UserId = userId }
        }.AsQueryable();

        var projectMockSet = new Mock<DbSet<Project>>();
        projectMockSet.As<IQueryable<Project>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<Project>(projects.Provider));
        projectMockSet.As<IQueryable<Project>>().Setup(m => m.Expression).Returns(projects.Expression);
        projectMockSet.As<IQueryable<Project>>().Setup(m => m.ElementType).Returns(projects.ElementType);
        projectMockSet.As<IQueryable<Project>>().Setup(m => m.GetEnumerator()).Returns(projects.GetEnumerator());
        projectMockSet.As<IAsyncEnumerable<Project>>().Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
            .Returns(new TestAsyncEnumerator<Project>(projects.GetEnumerator()));

        var taskMockSet = new Mock<DbSet<TaskItem>>();
        _contextMock.Setup(c => c.Projects).Returns(projectMockSet.Object);
        _contextMock.Setup(c => c.Tasks).Returns(taskMockSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var command = new CreateTaskCommand(projectId, "Test Task", "Description", DateTime.UtcNow.AddDays(7), TaskItemPriority.High);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Data!.Title.Should().Be("Test Task");
        result.Data.Status.Should().Be("Pending");
        result.Data.Priority.Should().Be("High");
        taskMockSet.Verify(m => m.Add(It.IsAny<TaskItem>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ProjectNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _currentUserMock.Setup(u => u.UserId).Returns(userId);

        var projects = new List<Project>().AsQueryable();
        var projectMockSet = new Mock<DbSet<Project>>();
        projectMockSet.As<IQueryable<Project>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<Project>(projects.Provider));
        projectMockSet.As<IQueryable<Project>>().Setup(m => m.Expression).Returns(projects.Expression);
        projectMockSet.As<IQueryable<Project>>().Setup(m => m.ElementType).Returns(projects.ElementType);
        projectMockSet.As<IQueryable<Project>>().Setup(m => m.GetEnumerator()).Returns(projects.GetEnumerator());
        projectMockSet.As<IAsyncEnumerable<Project>>().Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
            .Returns(new TestAsyncEnumerator<Project>(projects.GetEnumerator()));

        _contextMock.Setup(c => c.Projects).Returns(projectMockSet.Object);

        var command = new CreateTaskCommand(Guid.NewGuid(), "Task", "Desc", DateTime.UtcNow.AddDays(1), TaskItemPriority.Low);

        // Act & Assert
        await FluentActions.Invoking(() => _handler.Handle(command, CancellationToken.None))
            .Should().ThrowAsync<NotFoundException>();
    }
}
