namespace CamLib
{
    internal static class DataPersistenceEditorPrefs
    {
        private const string PrefKeyDisableIO = "DataPersistenceManagerEditor.PrefKeyDisableDataPersistence";
        private const string PrefKeyLoadBeforeFirstSceneLoad = "DataPersistenceManagerEditor.PrefKeyLoadBeforeFirstSceneLoad";
        private const string PrefKeyTestSelectedProfileId = "DataPersistenceManagerEditor.PrefKeyTestSelectedProfileId";

        internal static bool DisableIO
        {
#if UNITY_EDITOR
            get => UnityEditor.EditorPrefs.GetBool(PrefKeyDisableIO, false);
            set => UnityEditor.EditorPrefs.SetBool(PrefKeyDisableIO, value);
#else
            get => false;
#endif
        }

        internal static bool LoadInstancesOnEnterPlayMode
        {
#if UNITY_EDITOR
            get => UnityEditor.EditorPrefs.GetBool(PrefKeyLoadBeforeFirstSceneLoad, false);
            set => UnityEditor.EditorPrefs.SetBool(PrefKeyLoadBeforeFirstSceneLoad, value);
#else
            get => false;
#endif
        }
         
        internal static string TestSelectedProfileId
        {
#if UNITY_EDITOR
            get => UnityEditor.EditorPrefs.GetString(PrefKeyTestSelectedProfileId, string.Empty);
            set => UnityEditor.EditorPrefs.SetString(PrefKeyTestSelectedProfileId, value);
#else
            get => string.Empty;
#endif
        }
    }
}