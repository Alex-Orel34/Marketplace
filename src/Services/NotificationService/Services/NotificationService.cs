using NotificationService.Models;

namespace NotificationService.Services;

public class NotificationService : INotificationService
{
    public Task<Notification> SendNotificationAsync(SendNotificationRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<List<Notification>> SendBulkNotificationAsync(SendBulkNotificationRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<List<Notification>> GetUserNotificationsAsync(int userId)
    {
        throw new NotImplementedException();
    }

    public Task<Notification?> GetNotificationByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> MarkAsReadAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> MarkAllAsReadAsync(int userId)
    {
        throw new NotImplementedException();
    }
}

