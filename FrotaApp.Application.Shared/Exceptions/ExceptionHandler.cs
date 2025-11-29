using FrotaApp.Domain.Notifications;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace FrotaApp.Application.Shared.Exceptions
{
    public static class ExceptionHandler // ✅ MUDE para static
    {
        public static List<Notification> Handle(Exception ex, ILogger? logger = null)
        {
            var notifications = new List<Notification>();

            // ✅ LOG do erro completo
            logger?.LogError(ex, "Erro ao processar solicitação: {Message}", ex.Message);

            // ✅ Mensagens amigáveis para o cliente
            switch (ex)
            {
                case SqlException sqlEx:
                    notifications.AddRange(HandleSqlException(sqlEx));
                    break;

                default:
                    notifications.Add(new Notification("System", "Erro interno no servidor. Tente novamente."));
                    break;
            }

            return notifications;
        }

        private static List<Notification> HandleSqlException(SqlException sqlEx)
        {
            var notifications = new List<Notification>();

            switch (sqlEx.Number)
            {
                case 547: // FOREIGN KEY constraint
                    notifications.Add(new Notification("CategoryId", "A categoria selecionada não existe."));
                    break;

                case 2601: // UNIQUE constraint
                case 2627: // PRIMARY KEY violation
                    notifications.Add(new Notification("General", "Já existe um registro com esses dados."));
                    break;

                case 8152: // String or binary data would be truncated
                    notifications.Add(new Notification("General", "Algum campo excede o tamanho máximo permitido."));
                    break;

                case 208: // Invalid object name
                    notifications.Add(new Notification("System", "Erro de configuração do sistema."));
                    break;

                case 18456: // Login failed
                case 4060: // Cannot open database
                    notifications.Add(new Notification("System", "Problema temporário no servidor. Tente novamente."));
                    break;

                default:
                    notifications.Add(new Notification("System", "Erro no banco de dados. Tente novamente."));
                    break;
            }

            return notifications;
        }
    }
}