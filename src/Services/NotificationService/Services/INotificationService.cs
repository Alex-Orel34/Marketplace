using NotificationService.Models;

namespace NotificationService.Services;

public interface INotificationService
{
    Task<Notification> SendNotificationAsync(SendNotificationRequest request);
    Task<List<Notification>> SendBulkNotificationAsync(SendBulkNotificationRequest request);
    Task<List<Notification>> GetUserNotificationsAsync(int userId);
    Task<Notification?> GetNotificationByIdAsync(int id);
    Task<bool> MarkAsReadAsync(int id);
    Task<bool> MarkAllAsReadAsync(int userId);
}

