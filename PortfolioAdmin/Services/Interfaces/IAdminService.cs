public interface IAdminService
{
    Task<UserDto?> GetUserByIdAsync(int userId);
    Task<IEnumerable<UserDto>> GetAllUsersAsync(String? searchTerm = null);
    Task<bool> CreateUserAsync(UserDto user);
    Task<bool> UpdateUserAsync(UserDto user);
    Task DeleteUserAsync(int userId);

    Task<IEnumerable<ProjectDto>> GetProjectsAsync();
}