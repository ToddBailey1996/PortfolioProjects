namespace PortfolioAdmin.Models.ViewModels;
public class AdminViewModel
{
    public IEnumerable<UserDto> Users { get; set; } = new List<UserDto>();
    public IEnumerable<ProjectDto> Projects { get; set; } = new List<ProjectDto>();
}