using Abp.Application.Services;
using InternProject.Library.Notifications.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InternProject.Library.Notifications
{
    public interface INotificationAppService : IApplicationService
    {
        Task<List<NotificationDto>> GetMyNotificationsAsync();
        Task MarkAsReadAsync(int id);
        Task MarkAllAsRead();
        Task CheckAndGenerateSystemNotificationsAsync();
    }
}