using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Common;
using TaskManagement.Application.Features.Tasks.DTOs;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Application.Features.Tasks.Commands.UpdateTaskStatus;

public record UpdateTaskStatusCommand(
    Guid Id,
    TaskItemStatus Status
) : IRequest<ApiResponse<TaskItemDto>>;

public class UpdateTaskStatusCommandHandler : IRequestHandler<UpdateTaskStatusCommand, ApiResponse<TaskItemDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public UpdateTaskStatusCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<ApiResponse<TaskItemDto>> Handle(UpdateTaskStatusCommand request, CancellationToken cancellationToken)
    {
        var taskItem = await _context.Tasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == request.Id && t.Project.UserId == _currentUser.UserId, cancellationToken);

        if (taskItem is null)
            throw new NotFoundException(nameof(TaskItem), request.Id);

        taskItem.Status = request.Status;
        await _context.SaveChangesAsync(cancellationToken);

        var dto = new TaskItemDto
        {
            Id = taskItem.Id,
            Title = taskItem.Title,
            Description = taskItem.Description,
            Status = taskItem.Status.ToString(),
            DueDate = taskItem.DueDate,
            Priority = taskItem.Priority.ToString(),
            ProjectId = taskItem.ProjectId,
            CreatedAt = taskItem.CreatedAt
        };

        return ApiResponse<TaskItemDto>.SuccessResponse(dto, "Task status updated successfully.");
    }
}
