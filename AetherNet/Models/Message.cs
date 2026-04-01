using System;
using System.Collections.Generic;
using System.Text;

namespace AetherNet.Models
{
    public enum MessageType
    {
        Chat,
        TypingIndicator,
        Reaction
    }

    public class Message
    {
        public string MessageId { get; private set; }
        public string Content { get; set; }
        public string SenderId { get; set; }
        public DateTime SentAt { get; private set; }
        public DateTime ExpiresAt { get; set; }
        public List<string> SeenByNodeIds { get; private set; }
        public MessageType Type { get; set; }

        public Message(string content, string senderId, MessageType type, int lifetimeSeconds = 30)
        {
            MessageId = Guid.NewGuid().ToString();
            Content = content;
            SenderId = senderId;
            Type = type;
            SentAt = DateTime.UtcNow;
            ExpiresAt = SentAt.AddSeconds(lifetimeSeconds);
            SeenByNodeIds = new List<string>();
        }

        public bool IsExpired()
        {
            return DateTime.UtcNow > ExpiresAt;
        }

        public bool HasBeenSeenBy(string nodeId)
        {
            return SeenByNodeIds.Contains(nodeId);
        }

        public void MarkAsSeenBy(string nodeId)
        {
            if (!SeenByNodeIds.Contains(nodeId))
                SeenByNodeIds.Add(nodeId);
        }
    }
}