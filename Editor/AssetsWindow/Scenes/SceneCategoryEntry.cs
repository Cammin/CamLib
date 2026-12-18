using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CamLib.Editor
{
    public class SceneCategoryEntry
    {
        public string Path;
        public string Name;
        public int BuildIndex;
        public bool Addressable;
        
        private static readonly GUILayoutOption Width20 = GUILayout.Width(20);
        private static readonly GUILayoutOption Width30 = GUILayout.Width(30);

        private static GUIStyle _buttonStyle;
                
        public SceneCategoryEntry(string path)
        {
            Path = path;
            Name = System.IO.Path.GetFileNameWithoutExtension(Path);
            BuildIndex = SceneUtility.GetBuildIndexByScenePath(Path);
        }

        public void Draw()
        {
            _buttonStyle ??= new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleLeft
            };
            
            if (BuildIndex != -1)
            {
                GUILayout.Label(BuildIndex.ToString(), Width20);
            }
            else
            {
                GUILayout.Label(EditorGUIUtility.IconContent("Warning"), Width20);
            }

            if (GUILayout.Button(EditorGUIUtility.IconContent("Scene"), Width30))
            {
                GoToScene(Path);
            }
            
            if (GUILayout.Button(Name, _buttonStyle))
            {
                EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<Object>(Path));
            }

            void GoToScene(string path)
            {
                if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                {
                    EditorSceneManager.OpenScene(path);
                }
            }
        }
    }
}