using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VinTools.Utilities
{
    public static class TextureUtils
    {
        public static Texture2D Base64ToTexture(string base64)
        {
            Texture2D tex = new Texture2D(1, 1);
            tex.hideFlags = HideFlags.HideAndDontSave;
            tex.LoadImage(Convert.FromBase64String(base64));
            return tex;
        }
    }
}