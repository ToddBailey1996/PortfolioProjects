public class AdminService : IAdminService
{
    private readonly HttpClient _httpClient;
    public AdminService(HttpClient httpClient) 
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync(string? searchTerm = null)
    {
        // Simulate fetching data from a database or an external service
        if(!String.IsNullOrEmpty(searchTerm))
        {
            var allUsers = await _httpClient.GetFromJsonAsync<IEnumerable<UserDto>>("api/users") ?? new List<UserDto>();
            return allUsers.Where(u => u.Username.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
        }
        return await _httpClient.GetFromJsonAsync<IEnumerable<UserDto>>("api/users") ?? new List<UserDto>();

    }

    public async Task<UserDto?> GetUserByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<UserDto>($"api/users/{id}") ?? null;
    }
    public async Task DeleteUserAsync(int id)
    {
        await _httpClient.DeleteAsync($"api/users/{id}");
    }
    public async Task<IEnumerable<ProjectDto>> GetProjectsAsync()
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<ProjectDto>>($"api/projects") ?? new List<ProjectDto>();
    }

    public async Task<ProjectDto?> GetProjectAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<ProjectDto>($"api/projects/{id}");
    }


    public Task<bool> CreateUserAsync(UserDto user)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdateUserAsync(UserDto user)
    {
        throw new NotImplementedException();
    }

   
}