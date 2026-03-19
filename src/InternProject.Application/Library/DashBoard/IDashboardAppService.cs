using InternProject.Library.Dashboard.Dto;
using System.Threading.Tasks;

namespace InternProject.Library.Dashboard
{
    public interface IDashboardAppService
    {
        Task<DashboardDto> GetDashboardAsync();
    }
}