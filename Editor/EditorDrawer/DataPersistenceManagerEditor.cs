using UnityEditor;
using UnityEngine;

namespace CamLib.Editor
{
    /// <summary>
    /// A wonderful window that will let you tweak your save data manually so testing is easier.
    /// </summary>
    public abstract class DataPersistenceManagerEditor<T, TWindow> : UnityEditor.Editor 
        where T : GameData 
        where TWindow : DataPersistenceWindow<T>
    {
        private GUIContent nullContent = new GUIContent("null");
        
        public override void OnInspectorGUI()
        {
            DataPersistenceManager<T> manager = target as DataPersistenceManager<T>;
            
            if (GUILayout.Button("Open Profile Editor"))
            {
                DataPersistenceWindow<T>.GetWindow<TWindow>(manager, DataPersistenceEditorPrefs.TestSelectedProfileId);
            }
            
            EditorGUILayout.Space();
            base.OnInspectorGUI();
            EditorGUILayout.Space();

            if (!Application.isPlaying) return;
            
            foreach (var persistenceObj in manager.InstanceHandler.DataPersistenceObjects)
            {
                if (persistenceObj is not Component component || component == null)
                {
                    EditorGUILayout.ObjectField(nullContent, null, typeof(GameObject), true);
                    continue;
                }
                    
                EditorGUILayout.ObjectField(component.gameObject, typeof(GameObject), true);
            }

        }
    }
}