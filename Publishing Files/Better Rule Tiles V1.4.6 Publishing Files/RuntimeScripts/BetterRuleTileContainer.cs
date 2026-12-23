using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using VinTools.BetterRuleTiles.Internal;
using VinTools.Utilities;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Callbacks;
#endif

namespace VinTools.BetterRuleTiles
{
    public class BetterRuleTileContainer : ScriptableObject
    {
        #region Variables
        public EditorSettings settings = new EditorSettings();
        public List<UnityEngine.Object> _imageObjects = new List<Object>();
        [Space]
        public List<BetterRuleTile> _tileObjects = new List<BetterRuleTile>();
        public List<BetterHexagonalRuleTile> _hexTileObjects = new List<BetterHexagonalRuleTile>();
        public List<GridCell> _grid = new List<GridCell>();
        public List<TileData> _tiles = new List<TileData>();
        public List<UniversalSpriteData> _overrideSprites = new List<UniversalSpriteData>();
        public List<PresetBlock> _presetBlocks = new List<PresetBlock>();

        public List<GridCell> Grid { get => _grid; }
        public List<TileData> Tiles { get => _tiles; }

        #region Classes
        [System.Serializable]
        public class TileData
        {
            public int UniqueID;

            public string Name;
            public Texture2D Texture;

            public Color Color;
            public TileShape TextureShape;
            public bool MirrorTexX;
            public bool MirrorTexY;

            public Sprite DefaultSprite;
            public Tile.ColliderType ColliderType = Tile.ColliderType.Sprite;
            public GameObject DefaultGameObject;

            public bool uniqueTile = true;
            public int variationOf = -1;

            public List<int> variations = new List<int>();
            public List<CustomTileProperty> customProperties = new List<CustomTileProperty>();
        }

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

        [System.Serializable]
        public class EditorSettings
        {
            public GridShape _gridShape = GridShape.Square;

            public float _zoomAmount = 1;
            public Vector2Int _gridCellSize = new Vector2Int(32, 32);
            public Vector2 _tileRenderOffset = Vector2.zero;
            public Vector2 _gridOffset = Vector2.zero;

            public bool _lockWindows = true;
            public bool _hideSprites = false;
            public bool _showRuler = true;
            public bool _showModified = false;
            public bool _renderSmallGrid = false;
            public float _zoomTreshold = .35f;
            public int _drawerSize = 6;
            public bool _displaySpriteDrawer = true;
            public bool _displayUniversalSpriteSettings = false;
            public bool _saveSpriteDrawer = true;

            public int _drawerHeight = 50;
            public int _drawerCollumns = 2;
            public int _expandedDrawerCollumns = 10;

            public bool _renderLockedOverlay = false;
            public bool _renderLockedOutline = true;
            public Color _lockedOutlineColor = Color.red;

            //public bool _generatePalette = true;
            //public bool _addMissingRules = true;
            public bool _collapseSimilarRules = false;
            public bool _useUniversalSpriteSettings = false;
            public bool _treatSimilarTilesAsSame = false;

            public Color _presetBlockColor = new Color(255 / 255f, 147 / 255f, 15 / 255f);
        }

        public enum TileShape
        {
            Square = 0,
            [InspectorName("1x1 Slope")] Slope_1x1 = 10,
            [InspectorName("2x1 Slope Bottom")] Slope_2x1_Bottom = 11,
            [InspectorName("2x1 Slope Top")] Slope_2x1_Top = 12,
            Diamond = 20,
            Isometric = 22,
            [InspectorName("Hexagon Pointed Top")] HexagonPointedTop = 25,
            [InspectorName("Hexagon Flat Top")] HexagonFlatTop = 26,
            Circle = 30,
        }
        public enum GridShape
        {
            Square = 0,
            Isometric = 1,
            [InspectorName("Hexagonal - Pointed-Top")] HexagonalPointedTop = 2,
            [InspectorName("Hexagonal - Flat-Top")] HexagonalFlatTop = 3,
        }
        public enum Edge
        {
            Up,
            Down,
            Left,
            Right
        }

        [System.Serializable]
        public class UniversalSpriteData
        {
            public Sprite BaseSprite;

            public GameObject GameObject;
            public Sprite[] Sprites = new Sprite[0];
            public Tile.ColliderType ColliderType = Tile.ColliderType.Sprite;
            public ExtendedOutputSprite OutputSprite = ExtendedOutputSprite.Single;

            public float NoiseScale = .5f;
            public RuleTile.TilingRuleOutput.Transform RandomTransform = RuleTile.TilingRuleOutput.Transform.Fixed;

            public float MinAnimationSpeed = 1f;
            public float MaxAnimationSpeed = 1f;
            public Vector2Int PatternSize = Vector2Int.one;
        }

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

                public TileEdge(Vector2Int pos, Edge side)
                {
                    Side = side;
                    Pos = pos;
                }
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
        
        #endregion
        #endregion
    }
}
