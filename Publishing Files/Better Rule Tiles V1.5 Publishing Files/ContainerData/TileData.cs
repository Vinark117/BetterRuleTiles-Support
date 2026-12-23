using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using VinTools.BetterRuleTiles.Internal;

namespace VinTools.BetterRuleTiles
{
    public partial class BetterRuleTileContainer
    {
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
    }
}