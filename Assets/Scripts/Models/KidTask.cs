using System;

namespace Assets.Scripts.Models
{
    public class KidTask
    {
        public int Id { get; set; }
        public string KidId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }

        public DateTime TimeStart { get; set; }
        public DateTime? TimeEnd { get; set; }

        public bool IsCompleted { get; set; } = false;
        public bool IsRepetitive { get; set; } = false;
        public string RepeatDaysJson { get; set; } = "[]";

        public Kid Kid { get; set; }
    }
}
