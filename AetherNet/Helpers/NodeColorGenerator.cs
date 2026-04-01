using System;
using System.Collections.Generic;
using System.Text;

namespace AetherNet.Helpers
{
    public static class NodeColorGenerator
    {
        public static Color Generate(string nodeId)
        {
            int hash = Math.Abs(nodeId.GetHashCode());

            int r = (hash & 0xFF0000) >> 16;
            int g = (hash & 0x00FF00) >> 8;
            int b = (hash & 0x0000FF);

            r = (r % 156) + 100;
            g = (g % 156) + 100;
            b = (b % 156) + 100;

            return Color.FromRgb(r, g, b);
        }
    }
}
