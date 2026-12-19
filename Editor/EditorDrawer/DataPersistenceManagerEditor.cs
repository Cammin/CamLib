using System;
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

        private SerializedObject _serializedObject;
        public T _gameData;
        private SerializedProperty _propSaveData;

        private DataPersistenceManager<T> manager;
        
        private bool _showPersistenceObjects;

        private void OnEnable()
        {
            manager = target as DataPersistenceManager<T>;
            _serializedObject = new SerializedObject(this);
            _propSaveData = _serializedObject.FindProperty(nameof(_gameData));
        }

        public override void OnInspectorGUI()
        {
            if (GUILayout.Button("Open Profile Editor"))
            {
                DataPersistenceWindow<T>.GetWindow<TWindow>(manager, DataPersistenceEditorPrefs.TestSelectedProfileId);
            }
            
            EditorGUILayout.Space();
            base.OnInspectorGUI();
            EditorGUILayout.Space();

            if (!Application.isPlaying) return;

            _showPersistenceObjects = EditorGUILayout.BeginFoldoutHeaderGroup(
                _showPersistenceObjects,
                $"Persistence Objects ({manager.InstanceHandler.DataPersistenceObjects.Count})");

            if (_showPersistenceObjects)
            {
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
            EditorGUILayout.EndFoldoutHeaderGroup();
            
            _gameData = manager._activeData;
            EditorGUILayout.PropertyField(_propSaveData);

        }
    }
}