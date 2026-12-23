#if UNITY_EDITOR
using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace VinTools.BetterRuleTiles.Editor.Inspector
{
    [CustomEditor(typeof(BetterRuleTileContainer))]
    public class BetterRuleTileContainerInspector : UnityEditor.Editor
    {
        public Sprite BRTContainerIcon;
        public Sprite TilesetIcon;

        bool showInspector = false;

        public override void OnInspectorGUI()
        {
            EditorGUILayout.Space();
            GUILayout.Label("Editing tiles", EditorStyles.boldLabel);
            
            EditorGUILayout.Space();
            GUILayout.Label("These tiles were created with the tool \"Better Rule Tiles\" - a tool that significantly speeds up rule tile creation with a custom grid based editor. " +
                            "To edit this asset using its intended method, you'll have to add the \"Better Rule Tiles\" package to your project.",
                EditorStyles.wordWrappedLabel);
            if (EditorGUILayout.LinkButton("Get Better Rule Tiles on itch.io"))
                Application.OpenURL("https://vinarkgames.itch.io/better-rule-tiles");
            GUILayout.Space(5);
            GUILayout.Label("If you don't have the package, you can still edit the rule tiles using the traditional method.", EditorStyles.wordWrappedLabel);
            
            GUILayout.Space(20);
            
            /*serializedObject.Update();
            
            EditorGUILayout.LabelField("Tile References", EditorStyles.boldLabel);
            SerializedProperty tileObjectsProperty = serializedObject.FindProperty("_tileObjects");
            EditorGUILayout.PropertyField(tileObjectsProperty, true);
            if (GUILayout.Button("Add missing tiles")) AddMissingTileReferences(target as BetterRuleTileContainer, tileObjectsProperty);
            EditorGUILayout.Space();*/
            
            GUILayout.Label("BRT Container Properties", EditorStyles.boldLabel);
            if (!showInspector)
            {
                EditorGUILayout.HelpBox("This asset was not intended to be edited by users. Open the editor tool instead with the button above. Only view the content of this object for debugging purposes.", MessageType.Warning);
                if (GUILayout.Button("Display inspector")) showInspector = true;
            }
            if (showInspector) base.OnInspectorGUI();
            
            // Apply properties
            //serializedObject.ApplyModifiedProperties();
        }


        #region preview texture
        private BetterRuleTileContainer item { get { return (target as BetterRuleTileContainer); } }
        public override Texture2D RenderStaticPreview(string assetPath, Object[] subAssets, int width, int height)
        {
            Type t = GetType("UnityEditor.SpriteUtility");
            if (t != null)
            {
                MethodInfo method = t.GetMethod("RenderStaticPreview", new[] { typeof(Sprite), typeof(Color), typeof(int), typeof(int) });
                if (method != null)
                {
                    if (item.UseTileSet)
                    {
                        object ret = method.Invoke("RenderStaticPreview", new object[] { TilesetIcon, Color.white, width, height });
                        if (ret is Texture2D)
                            return ret as Texture2D;
                    }
                    else
                    {
                        object ret = method.Invoke("RenderStaticPreview", new object[] { BRTContainerIcon, Color.white, width, height });
                        if (ret is Texture2D)
                            return ret as Texture2D;
                    }
                }
            }

            return base.RenderStaticPreview(assetPath, subAssets, width, height);
        }

        private static Type GetType(string typeName)
        {
            var type = Type.GetType(typeName);
            if (type != null)
                return type;

            var currentAssembly = Assembly.GetExecutingAssembly();
            var referencedAssemblies = currentAssembly.GetReferencedAssemblies();
            foreach (var assemblyName in referencedAssemblies)
            {
                var assembly = Assembly.Load(assemblyName);
                if (assembly != null)
                {
                    type = assembly.GetType(typeName);
                    if (type != null)
                        return type;
                }
            }
            return null;
        }
        #endregion
    }
}
#endif