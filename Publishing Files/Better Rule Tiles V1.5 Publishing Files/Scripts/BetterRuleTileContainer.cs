using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;

namespace VinTools.BetterRuleTiles
{
    public partial class BetterRuleTileContainer : ScriptableObject
    {

        #region Variables
        [Header("Variables")]
        public EditorSettings settings = new EditorSettings();
        //[Space]
        public List<TileBase> _tileObjects = new List<TileBase>();
        [FormerlySerializedAs("_hexTileObjects")] public List<BetterHexagonalRuleTile> _oldHexTiles = new List<BetterHexagonalRuleTile>();
        public List<GridCell> _grid = new List<GridCell>();
        public List<TileData> _tiles = new List<TileData>();
        public List<UniversalSpriteData> _overrideSprites = new List<UniversalSpriteData>();
        public List<PresetBlock> _presetBlocks = new List<PresetBlock>();

        public List<GridCell> Grid { get => _grid; }
        public List<TileData> Tiles { get => _tiles; }

        #endregion
    }
}
