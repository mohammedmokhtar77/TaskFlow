using Microsoft.AspNetCore.Identity;

namespace TaskFlow.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    // Projects managed by this user
    public ICollection<Project> ManagedProjects { get; set; }
        = new List<Project>();

    // Projects created by this user
    public ICollection<Project> CreatedProjects { get; set; }
        = new List<Project>();

    // Projects this user belongs to
    public ICollection<ProjectMember> ProjectMemberships { get; set; }
        = new List<ProjectMember>();

    // Tasks assigned to this user
    public ICollection<TaskItem> AssignedTasks { get; set; }
        = new List<TaskItem>();

    // Tasks created by this user
    public ICollection<TaskItem> CreatedTasks { get; set; }
        = new List<TaskItem>();
}