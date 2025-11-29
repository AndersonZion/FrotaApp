using FrotaApp.Domain.Entities;
using FrotaApp.Domain.Validations.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace FrotaApp.Domain.Notifications
{
    /// <summary>
    /// Base para entidades que acumulam notificações (padroniza API).
    /// </summary>
    public abstract class NotifiableEntity : BaseEntity, IValidate
    {
        private readonly List<Notification> _notifications = [];

        public IReadOnlyCollection<Notification> Notifications => _notifications;
        public bool HasNotifications => _notifications.Count != 0;

        public void AddNotification(string property, string message)
        {
            if (string.IsNullOrWhiteSpace(property) || string.IsNullOrWhiteSpace(message))
                return;

            _notifications.Add(new Notification(property.Trim(), message.Trim()));
        }

        public void AddNotifications(IEnumerable<Notification> notifications)
        {
            if (notifications == null) return;
            foreach (var n in notifications.Where(n => n != null))
                _notifications.Add(n);
        }

        public void ClearNotifications() => _notifications.Clear();

        public abstract bool IsValid();
    }
}
