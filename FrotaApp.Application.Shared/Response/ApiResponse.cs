using FrotaApp.Application.Shared.Interfaces;
using FrotaApp.Domain.Notifications;
using System.Text.Json.Serialization;

namespace FrotaApp.Application.Shared.Response
{
    public class ApiResponse<T> : IApiResponse
    {
        public bool Success { get; }
        public string Message { get; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public T? Data { get; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public IEnumerable<Notification>? Errors { get; }

        public ApiResponse(bool success, string message, T? data, IEnumerable<Notification>? errors = null)
        {
            Success = success;
            Message = message;
            if (data is not null) Data = data;
            if (errors is not null) Errors = errors ?? [];
        }

        public static ApiResponse<T> Ok(string message, T? data)
            => new ApiResponse<T>(true, message, data);

        public static ApiResponse<T> Error(string message, IEnumerable<Notification> errors)
            => new ApiResponse<T>(false, message, default, errors);

        public static ApiResponse<T> Error(string message, string error)
            => new ApiResponse<T>(false, message, default, [new Notification("System", error)]);
    }
}