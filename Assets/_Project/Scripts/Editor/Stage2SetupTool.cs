using UnityEngine;
using UnityEditor;

namespace SlimeSwing.Editor
{
    public class Stage2SetupTool : EditorWindow
    {
        [MenuItem("Tools/Slime Swing/Setup Stage 2.1")]
        public static void ShowWindow()
        {
            GetWindow<Stage2SetupTool>("Stage 2.1 Setup");
        }

        private void OnGUI()
        {
            GUILayout.Label("Slime Swing - Stage 2.1 Setup", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            if (GUILayout.Button("Execute Setup Stage 2.1"))
            {
                Stage2SetupWorker.RunSetup();
            }
        }
    }
}

