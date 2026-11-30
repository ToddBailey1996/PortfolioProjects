using Microsoft.AspNetCore.Mvc;
using PortfolioAdmin.Models.ViewModels;
namespace PortfolioAdmin.Controllers;

public class AdminController : Controller
{

    IAdminService _adminService;
    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }
    public async Task<IActionResult> Index()
    {
         // Retrieve data from API
        var users = await _adminService.GetAllUsersAsync();
        var projects = await _adminService.GetProjectsAsync();

        // Populate ViewModel
        var viewModel = new AdminViewModel
        {
            Users = users,
            Projects = projects
        };

        // Pass ViewModel to View
        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Users(string? username)
    {
        var users = await _adminService.GetAllUsersAsync(username);
        return View(users);
    }

    public async Task<ActionResult> UserDetails(int id)
    {
        var user = await _adminService.GetUserByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }
        return View(user);
    }

    [HttpPost]
    public async Task<ActionResult> DeleteUser(int id)
    {
        
        await _adminService.DeleteUserAsync(id);
        return RedirectToAction("Index");
    }
    public async Task<IActionResult> Projects()
    {
        var projects = await _adminService.GetProjectsAsync();
        return View(projects);
    }


}