using System;
using System.Collections.Generic;
using System.Text;
using AetherNet.Helpers;

namespace AetherNet.Models
{
    public class Node
    {
        public string NodeId { get; private set; }
        public string ShortId { get; private set; }
        public string DisplayName { get; set; }
        public bool IsOnline { get; set; }
        public int ConnectedPeerCount { get; set; }
        public Color NodeColor => NodeColorGenerator.Generate(NodeId);
        public Node(string displayName)
        {
            NodeId = Guid.NewGuid().ToString();
            ShortId = NodeId.Substring(0, 4).ToUpper();
            DisplayName = displayName;
            IsOnline = false;
            ConnectedPeerCount = 0;
        }
    }


}
