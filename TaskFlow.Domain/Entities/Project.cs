using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Entities;

public class Project
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public ProjectStatus Status { get; set; } = ProjectStatus.Planned;

    // Required project manager
    public string ManagerId { get; set; } = string.Empty;
    public ApplicationUser Manager { get; set; } = null!;

    // User who created the project
    public string CreatedByUserId { get; set; } = string.Empty;
    public ApplicationUser CreatedByUser { get; set; } = null!;

    public ICollection<ProjectMember> Members { get; set; }
        = new List<ProjectMember>();

    public ICollection<TaskItem> Tasks { get; set; }
        = new List<TaskItem>();
}