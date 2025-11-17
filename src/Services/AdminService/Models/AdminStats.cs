namespace AdminService.Models;

public class AdminStats
{
    public int TotalUsers { get; set; }
    public int TotalProducts { get; set; }
    public int TotalOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public int PendingOrders { get; set; }
}

public class UserManagementRequest
{
    public int UserId { get; set; }
    public string? Role { get; set; }
    public bool? IsActive { get; set; }
}

