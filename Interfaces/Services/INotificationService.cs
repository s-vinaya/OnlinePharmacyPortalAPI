using ReactPharmacyPortal.DTOs;

namespace ReactPharmacyPortal.Interfaces.Services
{
    public interface INotificationService
    {
        Task<IEnumerable<NotificationDTO>> GetAllAsync();
        Task<NotificationDTO> GetByIdAsync(int id);
        Task<IEnumerable<NotificationDTO>> GetByUserIdAsync(int userId);
        Task<IEnumerable<NotificationDTO>> GetUnreadByUserIdAsync(int userId);
        Task<NotificationDTO> CreateAsync(CreateNotificationDto notificationDto);
        Task MarkAsReadAsync(int id);
        Task DeleteAsync(int id);
    }
}
