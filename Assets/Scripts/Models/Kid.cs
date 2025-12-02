using System;
using System.Collections.Generic;

namespace Assets.Scripts.Models
{
    public class Kid
    {
        public string Id { get; set; } = string.Empty;

        public string Name { get; set; }

        public int GameBalance { get; set; }

        public string AvatarUrl { get; set; }

        [NonSerialized]
        public List<KidTask> Tasks = new();
    }
}
