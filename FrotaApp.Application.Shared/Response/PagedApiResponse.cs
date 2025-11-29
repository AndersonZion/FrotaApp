using FrotaApp.Application.Shared.Interfaces;
using FrotaApp.Domain.Notifications;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FrotaApp.Application.Shared.Response
{
    public class PagedApiResponse<T> : IApiResponse
    {
        public bool Success { get; }
        public string Message { get; }
        public IEnumerable<Notification> Errors { get; }
        public List<T> Data { get; }
        public int PageNumber { get; }
        public int PageSize { get; }
        public int TotalCount { get; }
        public int TotalPages => PageSize > 0 ? (int)Math.Ceiling(TotalCount / (double)PageSize) : 0;
        public bool HasPrevious => PageNumber > 1;
        public bool HasNext => PageNumber < TotalPages;

        public PagedApiResponse(
            List<T> data,
            int totalCount,
            int pageNumber,
            int pageSize,
            string message = "Consulta paginada realizada com sucesso")
        {
            Success = true;
            Message = message;
            Data = data;
            TotalCount = totalCount;
            PageNumber = pageNumber;
            PageSize = pageSize;
            Errors = [];
        }

        public static PagedApiResponse<T> Create(
            List<T> data,
            int totalCount,
            int pageNumber,
            int pageSize,
            string message = "Consulta paginada realizada com sucesso")
        {
            return new PagedApiResponse<T>(data, totalCount, pageNumber, pageSize, message);
        }

        // ✅ Novo método genérico para mapear o tipo de dado
        public PagedApiResponse<TResult> Map<TResult>(Func<T, TResult> mapFunc)
        {
            // 1️ Transforma cada item da lista atual (Data)
            var mappedData = Data.Select(mapFunc).ToList();

            // 2️ Cria um NOVO PagedApiResponse com o novo tipo
            return PagedApiResponse<TResult>.Create(
                mappedData ,
                TotalCount,
                PageNumber,
                PageSize,
                Message
            );
        }
    }
}