using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace CamLib.Editor
{
    /// <summary>
    /// Derive this so you can use it with your GameData-derived class.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class DataPersistenceWindow<T> : EditorWindow where T : GameData
    {
        public T _gameData;
        public string _profileId;

        private SerializedObject _serializedObject;
        private SerializedProperty _propSaveData;
        private SerializedProperty _propManagerObj;
        private SerializedProperty _propId;

        [SerializeField] public DataPersistenceManager<T> _managerInstance;
        
        private SerializedObject _managerObj;
        private SerializedProperty _managerPropFileName;

        private GUIContent managerContent;
        
        private GUIContent contentPrefDisableIO;
        //private GUIContent contentPrefInitializeDataIfNull;
        private GUIContent contentPrefLoadInstancesOnEnterPlayMode;
        private GUIContent contentPrefTestSelectedProfileId;
        private GUIContent grabButton = new GUIContent("Grab", "Get the current data in runtime memory and paste it here");
        private GUIContent injectButton = new GUIContent("Inject", "Paste what's here into the game's runtime memory");
        
        
        
        private Vector2 scroll;
        
        public static void GetWindow<TWindow>(DataPersistenceManager<T> ctx = null, string initialProfileId = null) where TWindow : DataPersistenceWindow<T>
        {
            TWindow saveDataWindow = EditorWindow.GetWindow<TWindow>();
            saveDataWindow.titleContent = new GUIContent()
            {
                text = "Save Data",
                image = EditorGUIUtility.IconContent("d_SaveAs").image
            };
            saveDataWindow._managerInstance = ctx;
            saveDataWindow._profileId = initialProfileId;
        }

        private void OnEnable()
        {
            _serializedObject = new SerializedObject(this);
            _propId = _serializedObject.FindProperty(nameof(_profileId));
            _propManagerObj = _serializedObject.FindProperty(nameof(_managerInstance));
            _propSaveData = _serializedObject.FindProperty(nameof(_gameData));

            
             
            
            managerContent = new GUIContent("Manager Object", "The object that manages the data");

            contentPrefDisableIO = new GUIContent("Disable IO", EditorGUIUtility.IconContent("d_CacheServerDisabled").image, "Turns off saving/loading to disk. This won't disable data interactions in memory");
            contentPrefTestSelectedProfileId = new GUIContent("Test Selected Profile Id", EditorGUIUtility.IconContent("d_DebuggerEnabled").image, "Forceably start with a specific save file. Good for trying to reproduce a bug from a specific state");
            contentPrefLoadInstancesOnEnterPlayMode = new GUIContent("Load Entering Playmode", EditorGUIUtility.IconContent("Loading").image, "Normally instance data is only loaded upon SceneManager.sceneLoaded.\n When enabled, allows the usual sceneLoaded behavior for entering playmode into the immediate scene");
        }

        public void OnGUI()
        {
            _serializedObject.Update();

            float labelWidth = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = 190;
            DrawGui();
            EditorGUIUtility.labelWidth = labelWidth;
            _serializedObject.ApplyModifiedProperties();
        }
        
        
        private void DrawGui()
        {
            DataPersistenceEditorPrefs.DisableIO = EditorGUILayout.Toggle(contentPrefDisableIO, DataPersistenceEditorPrefs.DisableIO);
            DataPersistenceEditorPrefs.TestSelectedProfileId = EditorGUILayout.TextField(contentPrefTestSelectedProfileId, DataPersistenceEditorPrefs.TestSelectedProfileId);
            DataPersistenceEditorPrefs.LoadInstancesOnEnterPlayMode = EditorGUILayout.Toggle(contentPrefLoadInstancesOnEnterPlayMode, DataPersistenceEditorPrefs.LoadInstancesOnEnterPlayMode);
            
            EditorGUILayout.Space();
            
            EditorGUILayout.PropertyField(_propManagerObj, managerContent);
            if (_propManagerObj.objectReferenceValue == null)
            {
                EditorGUILayout.HelpBox("Assign the instance/prefab to begin", MessageType.Warning);
                return;
            }
            
            if (_managerObj == null)
            {
                _managerObj = new SerializedObject(_managerInstance);
                _managerPropFileName = _managerObj.FindProperty("_fileName");
            }
            _managerObj.Update();


            EditorGUILayout.PropertyField(_propId);
            if (string.IsNullOrEmpty(_propId.stringValue))
            {
                EditorGUILayout.HelpBox("Set a profile", MessageType.Warning);

                string[] dirs = Directory.GetDirectories(Application.persistentDataPath);
                foreach (string s in dirs)
                {
                    if (s.EndsWith("Unity")) continue;
                    
                    if (GUILayout.Button(s, EditorStyles.miniLabel))
                    {
                        _propId.stringValue = Path.GetFileName(s);
                        DropFocus();
                    }
                }

                return;
            }

            string dir = Path.Combine(Application.persistentDataPath, _propId.stringValue);
            string path = Path.Combine(dir, _managerPropFileName.stringValue);
            EditorGUILayout.LabelField(path, EditorStyles.miniLabel);

            bool dirExists = Directory.Exists(dir);
            
            
            bool fileExists = File.Exists(path);
            
            
            GUILayout.BeginHorizontal();
            
            if (GUILayout.Button("Save"))
            {
                _managerInstance.InitializeHandlers();
                _managerInstance.SaveToDisk(_profileId, _gameData);
                DropFocus();
            }

            using (new EditorGUI.DisabledScope(!fileExists || !dirExists))
            {
                if (GUILayout.Button("Load"))
                {
                    _managerInstance.InitializeHandlers();
                    _gameData = _managerInstance.LoadFromDisk(_profileId, true);

                    if (_gameData == null)
                    {
                        Debug.LogError("No data was found. ConstructNewData and SaveToDisk before data can be loaded.");
                    }
                    
                    DropFocus();
                }
                
                if (GUILayout.Button("Delete"))
                {
                    _managerInstance.InitializeHandlers();
                    _managerInstance.DeleteOnDisk(_profileId);
                    DropFocus();
                }
                
            }
            
            if (GUILayout.Button("Clear"))
            {
                _gameData = (T)Activator.CreateInstance(typeof(T));
                _gameData.OnConstruct();
                DropFocus();
            }
            
            using (new EditorGUI.DisabledScope(!Application.isPlaying))
            {
                if (GUILayout.Button(grabButton))
                {
                    var instance = FindAnyObjectByType<DataPersistenceManager<T>>();
                    instance.SaveInstances();
                    _gameData = instance._activeData;
                    DropFocus();
                }
                if (GUILayout.Button(injectButton))
                {
                    var instance = FindAnyObjectByType<DataPersistenceManager<T>>();
                    instance._activeData = _gameData;
                    instance.LoadInstances();
                    DropFocus();
                }
            }
            
            GUILayout.FlexibleSpace();
            
            if (GUILayout.Button("Open Save Path"))
            {
                Application.OpenURL(Application.persistentDataPath);
            }
            
            GUILayout.EndHorizontal();

            if (!dirExists)
            {
                EditorGUILayout.HelpBox("Directory does not yet exist; Can save but cannot load", MessageType.Info);
            }
            
            if (dirExists && !fileExists)
            {
                EditorGUILayout.HelpBox("File does not exist; Can save but cannot load. Check the folder's contents and ensure nothing is corrupted", MessageType.Warning);
            }
            
            if (_propSaveData == null)
            {
                EditorGUILayout.HelpBox("Save Data property appears to be null. Ensure your data is serializable", MessageType.Error);
                return;
            }
            
            GUILayout.BeginVertical(EditorStyles.helpBox);
            scroll = GUILayout.BeginScrollView(scroll);
            EditorGUILayout.PropertyField(_propSaveData);
            GUILayout.EndScrollView();
            GUILayout.Label("This is merely an editor. It does not display accurate data unless you Load.", EditorStyles.miniLabel);
            GUILayout.EndVertical();
        }

        private void DropFocus()
        {
            GUI.FocusControl(null);
            Repaint();
        }
    }
}