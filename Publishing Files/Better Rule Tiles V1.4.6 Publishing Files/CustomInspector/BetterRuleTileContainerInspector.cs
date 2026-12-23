#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using VinTools.BetterRuleTiles;

namespace VinToolsEditor.BetterRuleTiles
{
    [CustomEditor(typeof(BetterRuleTileContainer))]
    public class BetterRuleTileContainerInspector : Editor
    {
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
            GUILayout.Label("BRT Container Properties", EditorStyles.boldLabel);
            if (!showInspector)
            {
                EditorGUILayout.HelpBox("This asset was not intended to be edited by users. Only view the content of this object for debugging purposes.", MessageType.Warning);
                if (GUILayout.Button("Display inspector")) showInspector = true;
            }
            if (showInspector) base.OnInspectorGUI();
        }
    }
}

#endif