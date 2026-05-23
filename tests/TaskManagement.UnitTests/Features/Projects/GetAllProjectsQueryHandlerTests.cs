using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using TaskManagement.Application.Features.Projects.Queries.GetAllProjects;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;

namespace TaskManagement.UnitTests.Features.Projects;

public class GetAllProjectsQueryHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock;
    private readonly Mock<ICurrentUserService> _currentUserMock;
    private readonly GetAllProjectsQueryHandler _handler;

    public GetAllProjectsQueryHandlerTests()
    {
        _contextMock = new Mock<IApplicationDbContext>();
        _currentUserMock = new Mock<ICurrentUserService>();
        _handler = new GetAllProjectsQueryHandler(_contextMock.Object, _currentUserMock.Object);
    }

    [Fact]
    public async Task Handle_ReturnsProjectsForCurrentUser()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _currentUserMock.Setup(u => u.UserId).Returns(userId);

        var projects = new List<Project>
        {
            new() { Id = Guid.NewGuid(), Name = "Project 1", Description = "Desc 1", UserId = userId, Tasks = new List<TaskItem>() },
            new() { Id = Guid.NewGuid(), Name = "Project 2", Description = "Desc 2", UserId = userId, Tasks = new List<TaskItem>() },
            new() { Id = Guid.NewGuid(), Name = "Other Project", Description = "Desc 3", UserId = Guid.NewGuid(), Tasks = new List<TaskItem>() }
        }.AsQueryable();

        var mockSet = new Mock<DbSet<Project>>();
        mockSet.As<IQueryable<Project>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<Project>(projects.Provider));
        mockSet.As<IQueryable<Project>>().Setup(m => m.Expression).Returns(projects.Expression);
        mockSet.As<IQueryable<Project>>().Setup(m => m.ElementType).Returns(projects.ElementType);
        mockSet.As<IQueryable<Project>>().Setup(m => m.GetEnumerator()).Returns(projects.GetEnumerator());
        mockSet.As<IAsyncEnumerable<Project>>().Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
            .Returns(new TestAsyncEnumerator<Project>(projects.GetEnumerator()));

        _contextMock.Setup(c => c.Projects).Returns(mockSet.Object);

        var query = new GetAllProjectsQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Data.Should().HaveCount(2);
    }
}
