using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assets.Scripts.Models
{
    public class KidTask
    {
        public int Id { get; set; }
        public string KidId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Price { get; set; }
        public DateTime TimeStart { get; set; }
        public DateTime? TimeEnd { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsCompleted { get; set; } = false;
        public bool IsRepetitive => RepeatDays.Count > 0;
        public string RepeatDaysJson { get; set; } = "[]";
        public string CompletedDatesJson { get; set; } = "[]";

        [JsonIgnore]
        public List<DayOfWeek> RepeatDays
        {
            get => JsonConvert.DeserializeObject<List<DayOfWeek>>(RepeatDaysJson ?? "[]") ?? new List<DayOfWeek>();
            set => RepeatDaysJson = JsonConvert.SerializeObject(value);
        }

        [JsonIgnore]
        public List<DateTime> CompletedDates
        {
            get => JsonConvert.DeserializeObject<List<DateTime>>(CompletedDatesJson ?? "[]") ?? new List<DateTime>();
            set => CompletedDatesJson = JsonConvert.SerializeObject(value);
        }
    }
}
