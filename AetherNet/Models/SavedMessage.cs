using System;
using System.Collections.Generic;
using System.Text;

namespace AetherNet.Models
{
    public class SavedMessage
    {
        public int Id { get; set; }
        public string MessageId { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string SenderId { get; set; } = string.Empty;
        public string SenderName { get; set; } = string.Empty;
        public DateTime SentAt { get; set; }
        public bool IsPinned { get; set; }
        public DateTime SavedAt { get; set; }
    }
}