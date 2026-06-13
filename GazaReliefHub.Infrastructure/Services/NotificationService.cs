using GazaReliefHub.Application.Hubs;
using GazaReliefHub.Application.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace GazaReliefHub.Infrastructure.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly IUnitOfWork _unitOfWork;

        public NotificationService(
            IHubContext<NotificationHub> hubContext,
            IUnitOfWork unitOfWork)
        {
            _hubContext = hubContext;
            _unitOfWork = unitOfWork;
        }

        public async Task SendToUserAsync(Guid userId, string title, string message)
        {
            await _hubContext.Clients
                .Group($"user_{userId}")
                .SendAsync("ReceiveNotification", new { title, message });

            await SaveNotificationAsync(userId, title, message);
        }

        public async Task SendToRoleAsync(string role, string title, string message)
        {
            await _hubContext.Clients
                .Group($"role_{role}")
                .SendAsync("ReceiveNotification", new { title, message });
        }

        public async Task SendToAllAsync(string title, string message)
        {
            await _hubContext.Clients.All
                .SendAsync("ReceiveNotification", new { title, message });
        }

        private async Task SaveNotificationAsync(Guid userId, string title, string message)
        {
            var notification = new Domain.Entities.Notification
            {
                UserId = userId,
                Title = title,
                Message = message
            };

            await _unitOfWork.Notifications.AddAsync(notification);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}