using System.Collections.Generic;
using UnityEngine;

namespace CamLib
{
    public class DataPersistenceInstanceHandler<T> where T : GameData
    {
        /// <summary>
        /// The objects in the active scene that will interact with the save data 
        /// </summary>
        internal readonly List<IDataPersistence<T>> DataPersistenceObjects = new List<IDataPersistence<T>>();

        public void CacheAllSceneInstances() 
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning("Tried CacheAllSceneInstances outside playmode");
                return;
            }
            
            var monos = Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include);
            DataPersistenceObjects.Clear();
    
            foreach (var mono in monos)
            {
                if (mono is IDataPersistence<T> dataPersistenceObj)
                {
                    DataPersistenceObjects.Add(dataPersistenceObj);
                }
            }
        }
        
        public void SaveInstancesData(T activeData)
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning("Tried SaveInstancesData outside playmode");
                return;
            }
            
            // pass the data to other scripts so they can update it
            foreach (IDataPersistence<T> dataPersistenceObj in DataPersistenceObjects) 
            {
                if (dataPersistenceObj is Object obj && obj != null)
                {
                    dataPersistenceObj.SaveData(activeData);
                }
            }
        }
        
        public void LoadInstancesData(T activeData)
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning("Tried LoadInstancesData outside playmode");
                return;
            }
            
            // push the loaded data to all other scripts that need it
            foreach (IDataPersistence<T> dataPersistenceObj in DataPersistenceObjects)
            {
                if (dataPersistenceObj is Object obj && obj != null)
                {
                    dataPersistenceObj.LoadData(activeData);
                }
            }
        }

        public void AddNewInstance(T activeData, MonoBehaviour mono)
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning("Tried AddNewInstance outside playmode");
                return;
            }

            if (mono is not IDataPersistence<T> dataPersistenceObj)
            {
                Debug.LogWarning("Tried adding a non-data persistence object");
                return;
            }
            
            if (DataPersistenceObjects.Contains(dataPersistenceObj))
            {
                return;
            }
      
            DataPersistenceObjects.Add(dataPersistenceObj);
            dataPersistenceObj.LoadData(activeData);
        }
    }
}