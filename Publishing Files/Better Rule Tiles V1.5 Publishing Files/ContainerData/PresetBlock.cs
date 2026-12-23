using System.Collections.Generic;
using UnityEngine;

namespace VinTools.BetterRuleTiles
{
    public partial class BetterRuleTileContainer
    {
        [System.Serializable]
        public class PresetBlock
        {
            public List<Rect> Bounds = new List<Rect>();
            public List<TileEdge> Edges = new List<TileEdge>();
            public List<BlockEdgeSpan> EdgeSpans = new List<BlockEdgeSpan>();
            public List<CombinedTileEdge> CombinedEdges = new List<CombinedTileEdge>();

            public RuleTile.TilingRuleOutput.Transform BlockTransform = RuleTile.TilingRuleOutput.Transform.Fixed;

            [System.Serializable]
            public class BlockEdgeSpan
            {
                public Edge Side;
                public Vector2Int Pos1;
                public Vector2Int Pos2;
            }
            [System.Serializable]
            public class TileEdge
            {
                public Edge Side;
                public Vector2Int Pos;
            }
            [System.Serializable]
            public class CombinedTileEdge
            {
                public Vector2Int Pos;
                public bool EdgeUp = false;
                public bool EdgeDown = false;
                public bool EdgeRight = false;
                public bool EdgeLeft = false;
            }
        }
    }
}