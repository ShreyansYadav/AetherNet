using System;
using System.Collections.Generic;
using System.Text;
using AetherNet.Models;


namespace AetherNet.Services
{
    public class GossipService
    {
        private readonly Node _localNode;
        private readonly List<Node> _peers;
        private readonly List<Message> _messageCache;

        public event Action<Message>? OnMessageReceived;

        public GossipService(Node localNode)
        {
            _localNode = localNode;
            _peers = new List<Node>();
            _messageCache = new List<Message>();
        }

        public void AddPeer(Node peer)
        {
            if (!_peers.Any(p => p.NodeId == peer.NodeId))
            {
                _peers.Add(peer);
                _localNode.ConnectedPeerCount = _peers.Count;
            }
        }

        public void RemovePeer(string nodeId)
        {
            _peers.RemoveAll(p => p.NodeId == nodeId);
            _localNode.ConnectedPeerCount = _peers.Count;
        }

        public void Send(Message message)
        {
            message.MarkAsSeenBy(_localNode.NodeId);
            _messageCache.Add(message);
            Forward(message);
        }

        public void Receive(Message message)
        {
            if (message.HasBeenSeenBy(_localNode.NodeId))
                return;

            if (message.IsExpired())
                return;

            message.MarkAsSeenBy(_localNode.NodeId);
            _messageCache.Add(message);
            OnMessageReceived?.Invoke(message);
            Forward(message);
        }

        private void Forward(Message message)
        {
            foreach (var peer in _peers)
            {
                if (!message.HasBeenSeenBy(peer.NodeId))
                {
                    message.MarkAsSeenBy(peer.NodeId);
                }
            }
        }

        public void PurgeExpiredMessages()
        {
            _messageCache.RemoveAll(m => m.IsExpired());
        }
    }
}