using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using ReactPharmacyPortal.DTOs;
using ReactPharmacyPortal.Interfaces.Repositories;
using ReactPharmacyPortal.Interfaces.Services;
using ReactPharmacyPortal.Models;

namespace ReactPharmacyPortal.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _repo;
        private readonly IUserRepository _userRepo;
        private readonly IMapper _mapper;

        public NotificationService(INotificationRepository repo, IUserRepository userRepo, IMapper mapper)
        {
            _repo = repo;
            _userRepo = userRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<NotificationDTO>> GetAllAsync()
        {
            var notifications = await _repo.GetAllAsync();
            var sortedNotifications = notifications.OrderByDescending(n => n.CreatedAt);
            return _mapper.Map<IEnumerable<NotificationDTO>>(sortedNotifications);
        }

        public async Task<NotificationDTO> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Notification ID must be greater than zero");

            var notification = await _repo.GetByIdAsync(id);
            if (notification == null)
                return null;

            return _mapper.Map<NotificationDTO>(notification);
        }

        public async Task<IEnumerable<NotificationDTO>> GetByUserIdAsync(int userId)
        {
            if (userId <= 0)
                throw new ArgumentException("User ID must be greater than zero");

            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null)
                throw new ArgumentException($"User with ID {userId} not found");

            var notifications = await _repo.GetByUserIdAsync(userId);
            var userNotifications = notifications.OrderByDescending(n => n.CreatedAt);
            return _mapper.Map<IEnumerable<NotificationDTO>>(userNotifications);
        }

        public async Task<IEnumerable<NotificationDTO>> GetUnreadByUserIdAsync(int userId)
        {
            if (userId <= 0)
                throw new ArgumentException("User ID must be greater than zero");

            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null)
                throw new ArgumentException($"User with ID {userId} not found");

            var notifications = await _repo.GetUnreadByUserIdAsync(userId);
            var unreadNotifications = notifications.OrderByDescending(n => n.CreatedAt);
            return _mapper.Map<IEnumerable<NotificationDTO>>(unreadNotifications);
        }

        public async Task<NotificationDTO> CreateAsync(CreateNotificationDto notificationDto)
        {
            var user = await _userRepo.GetByIdAsync(notificationDto.UserId);
            if (user == null)
                throw new ArgumentException($"User with ID {notificationDto.UserId} not found");

            if (string.IsNullOrWhiteSpace(notificationDto.Title) || notificationDto.Title.Length < 3)
                throw new ArgumentException("Notification title must be at least 3 characters long");

            if (notificationDto.Title.Length > 200)
                throw new ArgumentException("Notification title cannot exceed 200 characters");

            if (string.IsNullOrWhiteSpace(notificationDto.Message) || notificationDto.Message.Length < 5)
                throw new ArgumentException("Notification message must be at least 5 characters long");

            if (notificationDto.Message.Length > 1000)
                throw new ArgumentException("Notification message cannot exceed 1000 characters");

            var userNotifications = await _repo.GetByUserIdAsync(notificationDto.UserId);
            var todayNotifications = userNotifications.Where(n => n.CreatedAt.Date == DateTime.Now.Date);
            if (todayNotifications.Count() >= 50)
                throw new InvalidOperationException("Maximum 50 notifications per day allowed per user");

            var notification = _mapper.Map<Notification>(notificationDto);
            notification.CreatedAt = DateTime.UtcNow;
            notification.IsRead = false;
            
            var createdNotification = await _repo.CreateAsync(notification);
            return _mapper.Map<NotificationDTO>(createdNotification);
        }

        public async Task MarkAsReadAsync(int id)
        {
            var notification = await _repo.GetByIdAsync(id);
            if (notification == null)
                throw new ArgumentException("Notification not found");

            if (notification.IsRead)
                return;

            await _repo.MarkAsReadAsync(id);
        }

        public async Task DeleteAsync(int id)
        {
            var notification = await _repo.GetByIdAsync(id);
            if (notification == null)
                throw new ArgumentException("Notification not found");

            await _repo.DeleteAsync(id);
        }
    }
}