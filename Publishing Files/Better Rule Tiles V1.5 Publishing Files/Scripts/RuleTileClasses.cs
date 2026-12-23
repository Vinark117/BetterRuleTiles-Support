using System;
using UnityEngine;
using static UnityEngine.RuleTile;


namespace VinTools.BetterRuleTiles.Internal
{
    [Serializable]
    public class ExtendedTilingRule : TilingRule
    {
        public ExtendedOutputSprite m_ExtendedOutputSprite;
        public Vector2Int m_PatternSize = Vector2Int.one;
        [NonSerialized] public BetterRuleTileContainer.GridCell brtCell;
        [NonSerialized] public int priorityGroup = 0;
        [NonSerialized] public int priorityModifier = 0;
    }

    [Serializable]
    public class ExtraTilingRule
    {
        public ExtendedOutputSprite m_ExtendedOutputSprite = ExtendedOutputSprite.Single;
        public Vector2Int m_Patternsize = Vector2Int.one;
    }

    public static class BetterRuleTileMethods
    {
        /// <summary>
        /// Get a sprite from a tiling rule data for a pattern based on the coordinate
        /// </summary>
        /// <param name="pos"></param>
        /// <param name="data"></param>
        /// <param name="extraData"></param>
        /// <returns></returns>
        public static Sprite GetPatternSprite(Vector3Int pos, TilingRule data, ExtraTilingRule extraData)
        {
            //check if array lenght matches the dimensions
            if (data.m_Sprites.Length != extraData.m_Patternsize.x * extraData.m_Patternsize.y) return null;

            //prevents the values to be negative
            while (pos.x < extraData.m_Patternsize.x) { pos.x += extraData.m_Patternsize.x; }
            while (pos.y < extraData.m_Patternsize.y) { pos.y += extraData.m_Patternsize.y; }

            //get the index on each axis
            int x = pos.x % extraData.m_Patternsize.x;
            int y = pos.y % extraData.m_Patternsize.y;

            //get the index in the array
            int index = x + (((extraData.m_Patternsize.y - 1) * extraData.m_Patternsize.x) - y * extraData.m_Patternsize.x);

            //returns the correct sprite
            return data.m_Sprites[index];
        }
    }

    public enum ExtendedOutputSprite
    {
        Single,
        Random,
        Animation,
        Pattern
    }
}