using FrotaApp.Domain.Notifications;

namespace FrotaApp.Application.Shared.Interfaces
{
    public interface IApiResponse
    {
        bool Success { get; }
        string Message { get; }
        IEnumerable<Notification>? Errors { get; }
    }
}
