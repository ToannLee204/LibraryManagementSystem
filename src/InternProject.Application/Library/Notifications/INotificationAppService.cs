using Abp.Application.Services.Dto;
using InternProject.Library.Notifications.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InternProject.Library.Notifications
{
    public interface INotificationAppService
    {
        Task<List<NotificationDto>> GetListAsync(NotificationInput input);
        Task CreateAsync(NotificationCreateInput input);
        Task MarkAsReadAsync(int id);
        Task MarkAllAsReadAsync(int readerId);
        Task DeleteAsync(int id);
    }
}