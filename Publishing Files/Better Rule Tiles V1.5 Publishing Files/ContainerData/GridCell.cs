using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using VinTools.BetterRuleTiles.Internal;

namespace VinTools.BetterRuleTiles
{
    public partial class BetterRuleTileContainer
    {
        [System.Serializable]
        public class GridCell
        {
            public Vector2Int Position;
            public Sprite Sprite;
            public int TileID;
            public bool UseDefaultSettings = true;
            public bool AreNeighborPositionsModified;
            public bool AreOutputSpritesModified;
            public bool Locked = false;
            public int Priority = 0;
            public int PriorityModifier = 0;
            public int info_InitialRuleOrder = -1;
            public int info_ExportedRuleOrder = -1;

            public bool _overrideUniversalSpriteSettings = false;
            public GameObject GameObject;
            public Sprite[] Sprites = new Sprite[0];
            public Tile.ColliderType ColliderType = Tile.ColliderType.Sprite;
            public ExtendedOutputSprite OutputSprite = ExtendedOutputSprite.Single;
            public RuleTile.TilingRuleOutput.Transform Transform = RuleTile.TilingRuleOutput.Transform.Fixed;
            public bool IncludeSpriteInOutput = false;

            public float NoiseScale = .5f;
            public RuleTile.TilingRuleOutput.Transform RandomTransform = RuleTile.TilingRuleOutput.Transform.Fixed;

            public float MinAnimationSpeed = 1f;
            public float MaxAnimationSpeed = 1f;
            public Vector2Int PatternSize = Vector2Int.one;

            public List<Vector3Int> NeighborPositions;
        }
    }
}