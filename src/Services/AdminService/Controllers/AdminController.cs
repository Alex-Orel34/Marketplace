using AdminService.Models;
using AdminService.Services;
using Microsoft.AspNetCore.Mvc;

namespace AdminService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        // TODO: Implement
        return Ok();
    }

    [HttpPut("users/{userId}/role")]
    public async Task<IActionResult> UpdateUserRole(int userId, [FromBody] string role)
    {
        // TODO: Implement
        return Ok();
    }

    [HttpPut("users/{userId}/deactivate")]
    public async Task<IActionResult> DeactivateUser(int userId)
    {
        // TODO: Implement
        return Ok();
    }

    [HttpPut("users/{userId}/activate")]
    public async Task<IActionResult> ActivateUser(int userId)
    {
        // TODO: Implement
        return Ok();
    }
}

