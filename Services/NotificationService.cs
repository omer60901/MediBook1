namespace MediBook.Services
{
    public class NotificationItem
    {
        public int Id { get; set; }
        public string Message { get; set; } = "";
        public string Type { get; set; } = "info"; // info, success, warning
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsRead { get; set; } = false;
        public int TargetUserId { get; set; } // למי ההתראה
    }

    /// <summary>
    /// מערכת התראות בזמן אמת – מבוסס על אירועים של C#.
    /// כשתור נקבע/מבוטל, השירות מדליק אירוע שה-Navbar מאזין לו.
    /// </summary>
    public class NotificationService
    {
        private readonly List<NotificationItem> _notifications = new();
        private int _nextId = 1;

        // אירוע שמתרחש כשיש התראה חדשה
        public event Action? OnNotificationAdded;

        // הוסף התראה
        public void Notify(int targetUserId, string message, string type = "info")
        {
            _notifications.Add(new NotificationItem
            {
                Id = _nextId++,
                Message = message,
                Type = type,
                TargetUserId = targetUserId
            });
            OnNotificationAdded?.Invoke();
        }

        // קבל התראות לא נקראות למשתמש
        public List<NotificationItem> GetUnread(int userId) =>
            _notifications
                .Where(n => n.TargetUserId == userId && !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .ToList();

        // קבל כל ההתראות למשתמש
        public List<NotificationItem> GetAll(int userId) =>
            _notifications
                .Where(n => n.TargetUserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Take(20)
                .ToList();

        // סמן כנקרא
        public void MarkRead(int userId)
        {
            foreach (var n in _notifications.Where(n => n.TargetUserId == userId))
                n.IsRead = true;
            OnNotificationAdded?.Invoke();
        }

        public int UnreadCount(int userId) => GetUnread(userId).Count;
    }
}
