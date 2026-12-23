using System.Collections.Generic;
using UnityEngine;

namespace VinTools.BetterRuleTiles
{
    public partial class BetterRuleTileContainer
    {
        [Header("Tileset editor")]
        public bool UseTileSet = false;
        public List<SpriteSheet> _spriteSheets = new List<SpriteSheet>();
        public Vector2Int _spriteSheetCurrentOffset = Vector2Int.zero;

        [System.Serializable]
        public class SpriteSheet
        {
            //this number indicates how large is the neighboring area, in this case it's 3x3
            public int TilesetNeighboringSize; 

            public Texture2D Texture;
            public List<Sprite> Sprites = new List<Sprite>();

            [Tooltip("Coordinates of the sprites on the better rule tiles grid, with space in-between")]
            public List<Vector2Int> GridCoords = new List<Vector2Int>();

            [Tooltip("Coordinates of the sprite on the texture")]
            public List<Vector2Int> TexturePositions = new List<Vector2Int>();

            public Vector2Int SpritePixelSize; //the size of sprites in pixels
            public Vector2Int SpritePixelPadding;
            public Vector2Int SpriteCount;

            [Tooltip("The offset in grid coordinates where the tiles start")]
            public Vector2Int Offset;
        }
    }
}