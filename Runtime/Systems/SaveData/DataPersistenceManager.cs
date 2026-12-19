using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CamLib
{
    /// <summary>
    /// Derive an empty class from this where T is the data class you want to serialize.
    /// Add this component to your scene to manage save data.
    /// Based on the save system from Trevor Mock https://github.com/shapedbyrainstudios/save-load-system
    /// </summary>
    public abstract class DataPersistenceManager<T> : Singleton<DataPersistenceManager<T>> where T : GameData
    {
        [SerializeField] private string _fileName = "save.data";
        [SerializeField] private bool _useEncryption;
        [SerializeField] private bool _loadInstancesOnSceneLoad = true;
        [SerializeField] private bool _saveInstancesOnQuit = true;
        [SerializeField] private bool _saveToDiskOnQuit = true;

        /// <summary>
        /// Our active hot save data. it will eventually read/write with a specified profile
        /// </summary>
        internal T _activeData;
        
        /// <summary>
        /// Class built to handle the instances in the scene
        /// </summary>
        internal DataPersistenceInstanceHandler<T> InstanceHandler;
        
        /// <summary>
        /// Object that saves/loads the data to/from a file
        /// </summary>
        private FileDataHandler<T> _dataHandler;
        
        /// <summary>
        /// Current profile. Talks to the file reader/writer
        /// </summary>
        private string _selectedProfileId = "";
        
        /// <summary>
        /// Current active data
        /// </summary>
        protected T Data => _activeData;

        protected override void Awake() 
        {
            base.Awake();

            if (!_doNotDestroyOnLoad)
            {
                Debug.LogWarning("💾 DataPersistenceManager should be DoNotDestroyOnLoad", gameObject);
            }
            
            InitializeHandlers();
            SetupEditorTest();
        }

        public virtual void OnEnable() 
        {
            if (_loadInstancesOnSceneLoad) SceneManager.sceneLoaded += SceneLoaded;
        }

        public virtual void OnDisable() 
        {
            if (_loadInstancesOnSceneLoad) SceneManager.sceneLoaded -= SceneLoaded;
        }

        
        private void Start()
        {
            TryAutoLoadFirstScene();
        }
        
        private void OnApplicationQuit()
        {
            if (_saveInstancesOnQuit) SaveInstances();
            if (_saveToDiskOnQuit) SaveToDisk();
        }
        
        internal void InitializeHandlers()
        {
            _dataHandler = new FileDataHandler<T>(Application.persistentDataPath, _fileName, _useEncryption);
            InstanceHandler = new DataPersistenceInstanceHandler<T>();
        }
        
        /// <summary>
        /// This is a demonstration of how to use the data persistence system in a game:
        /// Set a profile and then LoadFromDisk. If none is loaded, then ConstructNewData.
        /// </summary>
        private void SetupEditorTest()
        {
            //test a specific profile id. this skips needing to set it from a main menu etc
            string testProfile = DataPersistenceEditorPrefs.TestSelectedProfileId;
            if (string.IsNullOrEmpty(testProfile))
            {
                return;
            }

            Debug.Log($"💾 TEST \"{testProfile}\"", gameObject);
            
            SetProfile(testProfile);
            LoadFromDisk();
                
            if (_activeData == null) 
            {
                Debug.Log($"💾 TEST loading didn't exist; ConstructNewData", gameObject);
                ConstructNewData();
            }
        }

        private void TryAutoLoadFirstScene()
        {
            //AutoLoadFirstScene is only necessary if you are entering play mode straight into the level
            if (DataPersistenceEditorPrefs.LoadInstancesOnEnterPlayMode)
            {
                Debug.Log($"💾 TEST AutoLoadFirstScene", gameObject);
                SceneLoaded(default, default);
            }
        }
        
        [PublicAPI]
        public void SetProfile(string newProfileId) 
        {
            _selectedProfileId = newProfileId;
        }
        
        /// <summary>
        /// Deletes a profile's directory, destroying both the save data and the backup
        /// </summary>
        [PublicAPI]
        public void DeleteOnDisk(string profileId) 
        {
            _dataHandler.DeleteOnDisk(profileId);
            _activeData = null;
            _selectedProfileId = null;
        }

        /// <summary>
        /// Important to use in the game 
        /// </summary>
        [PublicAPI]
        public void ConstructNewData()
        {
            _activeData = (T)Activator.CreateInstance(typeof(T));
            _activeData.OnConstruct();
        }
        
        private void SceneLoaded(Scene scene, LoadSceneMode mode)
        {
            InstanceHandler.CacheAllSceneInstances();
            LoadInstances();
        }
        
        /// <summary>
        /// Not needed unless we want to explicitly reload instance data. Already handled upon scene loaded.
        /// </summary>
        [PublicAPI]
        public void LoadInstances()
        {
            OnBeforePersistentObjectsLoadData();
            InstanceHandler.LoadInstancesData(_activeData);
        }
        
        /// <summary>
        /// Important!
        /// Call this before you load a new scene so that persistence objects properly write their state before they are destroyed!
        /// This writes to the current profile data.
        /// </summary>
        [PublicAPI]
        public void SaveInstances()
        {
            OnBeforePersistentObjectsSaveData();
            InstanceHandler.SaveInstancesData(_activeData);
        }
        
        /// <summary>
        /// Use if something new is spawned in runtime and we want to save it. Useful for sandbox mechanics.
        /// </summary>
        [PublicAPI]
        public void AddNewInstance(MonoBehaviour obj)
        {
            InstanceHandler.AddNewInstance(_activeData, obj);
        }
        
        /// <summary>
        /// Loads a profile. Can return null if there's no file found.
        /// </summary>
        [PublicAPI]
        public T LoadFromDisk(string profileId = null, bool fromEditorWindow = false)
        {
            profileId ??= _selectedProfileId;

            _activeData = _dataHandler.ReadFromDisk(profileId);
            
            if (_activeData == null) return null;

            TryMigrateVersion();
            return _activeData;
        }

        /// <summary>
        /// This writes to disk. Saving is automatic upon closing the game, but also this is usable if you'd like to save to disk in the middle of runtime in case the game crashes, etc.
        /// </summary>
        [PublicAPI]
        public void SaveToDisk(string profileId = null, T editorWindowData = null)
        {
            bool fromEditorWindow = editorWindowData != null;
            profileId ??= _selectedProfileId;
            
            if (fromEditorWindow)
            {
                _activeData = editorWindowData;
            }

            if (_activeData == null) 
            {
                Debug.LogError($"💾 Tried to save NULL data to \"{profileId}\", cancelled.", gameObject);
                return;
            }
            
            //only force a version naturally if it's not artificially overridden by the editor
            if (editorWindowData == null)
            {
                _activeData.BuildVersion = Application.version;
            }
            _activeData.LastUpdated = DateTime.Now.ToBinary();
            
            _dataHandler.WriteToDisk(profileId, _activeData);
        }

        /// <summary>
        /// Loads every single profile from inside the root directory
        /// </summary>
        [PublicAPI]
        public Dictionary<string, T> LoadAllProfiles() 
        {
            return _dataHandler.LoadAllProfiles();
        }
        
        /// <summary>
        /// If there are save-related bugs like broken unique ids, this can be used to repair it. It will also update the version
        /// </summary>
        private void TryMigrateVersion()
        {
            string lastVersionString = _activeData.BuildVersion;
            string currentVersionString = Application.version;
            
            try
            {
                Version lastVersion = new Version(lastVersionString);
                Version currentVersion = new Version(currentVersionString);

                if (lastVersion != currentVersion)
                {
                    Debug.LogWarning($"💾 Migrate Save data! from {lastVersion} to {currentVersion}", gameObject);
                    _activeData.MigrateVersion(lastVersion, currentVersion);
                    _activeData.BuildVersion = Application.version;
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"💾 Failed migration attempt: from \"{lastVersionString}\" to \"{currentVersionString}\":\n{e}", gameObject);
            }
        }
        
        /// <summary>
        /// When the save data is loaded, but before the data is applied for all persistence objects. Use if you want to authorize something beforehand straight from this manager
        /// </summary>
        protected virtual void OnBeforePersistentObjectsLoadData()
        {
        }
        
        /// <summary>
        /// Before any SaveInstances. Use if you want to authorize something beforehand straight from this manager
        /// </summary>
        protected virtual void OnBeforePersistentObjectsSaveData()
        {
        }
        
        /// <summary>
        /// Gives null if no profiles. Useful for finding the most recent profile for a "continue" button on the main menu.
        /// </summary>
        public string GetMostRecentProfileId()
        {
            var profiles = _dataHandler.LoadAllProfiles(false);
            string mostRecentProfileId = null;
            
            foreach (KeyValuePair<string, T> pair in profiles) 
            {
                string profileId = pair.Key;
                T gameData = pair.Value;

                if (gameData == null) 
                {
                    continue;
                }
                
                if (mostRecentProfileId == null) 
                {
                    mostRecentProfileId = profileId;
                    continue;
                }
                
                DateTime mostRecentDateTime = DateTime.FromBinary(profiles[mostRecentProfileId].LastUpdated);
                DateTime newDateTime = DateTime.FromBinary(gameData.LastUpdated);
                if (newDateTime > mostRecentDateTime) 
                {
                    mostRecentProfileId = profileId;
                }
            }
            return mostRecentProfileId;
        }
    }
}
