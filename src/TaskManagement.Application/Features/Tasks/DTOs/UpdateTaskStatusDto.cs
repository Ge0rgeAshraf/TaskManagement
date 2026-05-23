using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Features.Tasks.DTOs;

public class UpdateTaskStatusDto
{
    public TaskItemStatus Status { get; set; }
}
